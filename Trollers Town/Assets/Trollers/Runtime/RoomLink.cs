using System;
using System.Text;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#else
using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Threading;
using System.Threading.Tasks;
#endif

namespace TT
{
    // One session per game. Unity objects and JSON parsing stay on the main thread.
    internal sealed class RoomLink : IDisposable
    {
        readonly byte[] buffer=new byte[98304];
#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void TTStart(string url);
        [DllImport("__Internal")] static extern int TTStatus();
        [DllImport("__Internal")] static extern int TTPop(byte[] bytes,int capacity);
        [DllImport("__Internal")] static extern void TTWrite(string data);
        [DllImport("__Internal")] static extern void TTClose();
        public RoomLink(string url)=>TTStart(url);
        public bool Failed=>TTStatus()>=2;
        public bool Ready=>TTStatus()==1;
        public void Send(string data){if(Ready)TTWrite(data);}
        public string Read(){
            int n=TTPop(buffer,buffer.Length);
            return n>0?Encoding.UTF8.GetString(buffer,0,n):null;
        }
        public void Dispose()=>TTClose();
#else
        readonly ClientWebSocket ws=new ClientWebSocket();
        readonly ConcurrentQueue<string> output=new ConcurrentQueue<string>(),input=new ConcurrentQueue<string>();
        readonly CancellationTokenSource stop=new CancellationTokenSource();
        readonly SemaphoreSlim signal=new SemaphoreSlim(0);
        volatile bool disconnected,connected;
        public bool Ready=>connected&&!disconnected;
        public bool Failed=>disconnected;
        public RoomLink(string url){
            var uri=new Uri(url);
            _=Task.Run(()=>Open(uri));
        }
        async Task Open(Uri uri){
            try{
                await ws.ConnectAsync(uri,stop.Token).ConfigureAwait(false);
                connected=true;
                var writing=Write();
                try{
                    int size=0;
                    while(!stop.IsCancellationRequested){
                        var result=await ws.ReceiveAsync(new ArraySegment<byte>(buffer,size,buffer.Length-size),stop.Token).ConfigureAwait(false);
                        if(result.MessageType!=WebSocketMessageType.Text)break;
                        size+=result.Count;
                        if(size>=buffer.Length||input.Count>96)break;
                        if(!result.EndOfMessage)continue;
                        input.Enqueue(Encoding.UTF8.GetString(buffer,0,size));
                        size=0;
                    }
                }finally{stop.Cancel();await writing.ConfigureAwait(false);}
            }catch(Exception e){if(!stop.IsCancellationRequested)UnityEngine.Debug.LogWarning("Conexión de sala · "+e.Message);}
            finally{disconnected=true;ws.Dispose();}
        }
        async Task Write(){
            try{
                while(!stop.IsCancellationRequested){
                    await signal.WaitAsync(stop.Token).ConfigureAwait(false);
                    if(!output.TryDequeue(out var text))continue;
                    var bytes=new ArraySegment<byte>(Encoding.UTF8.GetBytes(text));
                    await ws.SendAsync(bytes,WebSocketMessageType.Text,true,stop.Token).ConfigureAwait(false);
                }
            }catch(Exception){stop.Cancel();disconnected=true;}
        }
        public void Send(string data){
            if(!Ready||output.Count>8)return;
            output.Enqueue(data);signal.Release();
        }
        public string Read()=>input.TryDequeue(out var message)?message:null;
        public void Dispose(){
            disconnected=true;stop.Cancel();
            try{ws.Abort();}catch(ObjectDisposedException){}
        }
#endif
    }
}
