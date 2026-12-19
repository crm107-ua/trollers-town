using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;

namespace TT
{
    public sealed partial class Friday
    {
        [Serializable] sealed class ChatSend
        {
            public string Op="chat",Text;
        }
        sealed class ChatEntry
        {
            public string who;
            public GUIContent line;
            public bool own;
            public float received;
        }
        const int ChatLimit=96;
        const string ChatControl="MensajeSala";
        readonly List<ChatEntry> chatLog=new List<ChatEntry>(12);
        bool chatOpen;
        string chatDraft="";
        float chatNext,chatWait;
        GUIStyle chatText,chatEdit;
        Rect chatBounds;

        void EndChat()
        {
            chatOpen=false;
            chatDraft="";
            skipLook=true;
        }
        void ClearChat()
        {
            EndChat();
            chatLog.Clear();
            chatNext=chatWait=0;
            chatBounds=default;
        }

        // Unity uses UTF-16. Keep surrogate pairs intact when truncating a
        // paste, and use the same scalar count as the server's rune limit.
        static string ChatPlain(string raw,out int length)
        {
            length=0;
            if(string.IsNullOrEmpty(raw))return "";
            var clean=new System.Text.StringBuilder(Min(raw.Length,ChatLimit*2));
            for(int i=0;i<raw.Length&&length<ChatLimit;i++){
                char c=raw[i];
                if(char.IsSurrogatePair(raw,i)){
                    clean.Append(c).Append(raw[++i]);
                }else if(char.IsWhiteSpace(c))clean.Append(' ');
                else if(char.IsSurrogate(c)||char.IsControl(c)||
                    char.GetUnicodeCategory(c)==System.Globalization.UnicodeCategory.Format)continue;
                else clean.Append(c=='<'?'‹':c=='>'?'›':c);
                length++;
            }
            return clean.ToString();
        }

        void ReadChat(RoomPacket data)
        {
            if(myState==null||n==null||data.Room!=roomNumber||data.Seed!=n.seed||endOfWaves)return;
            if(data.Op=="chatWait"){chatWait=Time.unscaledTime+1.25f;return;}
            string value=ChatPlain(data.Text,out _).Trim();
            if(value.Length==0)return;
            string author=EventPlayer(data.Nick,data.Actor);
            if(chatLog.Count>=12)chatLog.RemoveAt(0);
            chatLog.Add(new ChatEntry{line=new GUIContent(value),who=author,own=data.Id==myState.Id,
                received=Time.unscaledTime});
        }

        // RoomPump and global audio run before this gate. A writer stays
        // visible, vulnerable, and subject to normal gravity and respawns.
        bool ChatInput()
        {
            if(!live||myState==null||socket==null||endOfWaves||encounter==null||!encounter.online){
                if(chatOpen)EndChat();
                return false;
            }
            bool enter=Down(Key.Enter)||Down(Key.NumpadEnter);
            if(!chatOpen){
                if(!enter||Held(Key.LeftCtrl)||Held(Key.RightCtrl))return false;
                chatOpen=true;
                chatDraft="";
                stride=default;
                running=false;
            }else if(Down(Key.Escape)){EndChat();return true;}
            else if(enter&&!Held(Key.LeftCtrl)&&!Held(Key.RightCtrl)){
                string message=chatDraft.Trim();
                if(message.Length==0){EndChat();return true;}
                if(Time.unscaledTime<chatNext)chatWait=chatNext;
                else if(socket.Ready){
                    socket.Send(JsonUtility.ToJson(new ChatSend{Text=message}));
                    chatNext=Time.unscaledTime+1.1f;
                    EndChat();
                    return true;
                }
            }
            float dt=Time.deltaTime;
            toastTime-=dt;invTimer-=dt;glitch-=dt;
            var e=encounter;
            e.delay-=dt;e.marker-=dt;e.recoil=Max(0,e.recoil-dt*7);
            RecoverAim(dt);
            if(e.hp>0){
                Move(dt);
                TrackCamera();
                ShowWeapon(e);
            }
            RefreshRadar(dt);
            return true;
        }

        // Reserve the right gutter between the invite button and loadout.
        // Chat sits clear of the rescue prompts, crosshair and the minimap.
        void ChatHUD()
        {
            if(endOfWaves||myState==null||!chatOpen&&Held(Key.Tab))return;
            if(chatText==null){
                chatText=new GUIStyle(regular){fontSize=16,alignment=TextAnchor.UpperLeft,
                    wordWrap=true,richText=false,clipping=TextClipping.Clip};
                chatText.normal.textColor=White;
                chatEdit=new GUIStyle(edit){alignment=TextAnchor.MiddleLeft,fontSize=17,
                    wordWrap=false,richText=false,clipping=TextClipping.Clip};
                chatEdit.normal.textColor=White;chatEdit.focused.textColor=White;
            }
            float now=Time.unscaledTime;
            float x=coOp&&myState.HP<=0?966:892;
            float w=1244-x;
            bool waiting=now<chatWait;
            float bottom=532;
            if(chatOpen){
                bottom-=67;
                Box(x,bottom,w,67,Alpha(Ink,.97f));
                Box(x,bottom,3,67,Mint);
                Box(x+11,bottom+5,w-22,31,Slate);
                GUI.SetNextControlName(ChatControl);
                string draft=GUI.TextField(new Rect(x+16,bottom+5,w-32,31),chatDraft,ChatLimit*2,chatEdit);
                if(GUI.GetNameOfFocusedControl()!=ChatControl)GUI.FocusControl(ChatControl);
                if(draft!=chatDraft)chatDraft=ChatPlain(draft,out chatLength);
                if(chatDraft.Length==0)Text(x+22,bottom+5,w-40,31,"Escribe en la sala…",15,Mist,false);
                Text(x+13,bottom+37,w-67,27,waiting?"Espera un momento":"Intro   Enviar    ·    Esc   Cancelar",13,waiting?Orange:Mint);
                Text(x+w-64,bottom+37,50,27,(chatDraft.Length>0?chatLength:0)+"/"+ChatLimit,12,
                    chatDraft.Length>0&&chatLength==ChatLimit?Orange:Mist,true,TextAnchor.MiddleRight);
            }else{
                bottom-=30;
                float label=waiting?214:169;
                Box(1244-label,bottom,label,30,Alpha(Ink,.80f));
                Center(1244-label,bottom,label,30,waiting?"Espera entre mensajes":"Intro    Chat de sala",14,waiting?Orange:Mint);
            }
            if(Event.current.type!=EventType.Repaint)return;
            float left=chatOpen?x:1244-(waiting?214:169);
            for(int i=chatLog.Count-1;i>=0;i--){
                var row=chatLog[i];
                float age=now-row.received;
                if(!chatOpen&&(age>8||i<chatLog.Count-3))break;
                float h=Ceil(chatText.CalcHeight(row.line,w-26))+32;
                if(bottom-h<171)break;
                bottom-=h+4;left=x;
                Color mark=row.own?Mint:Peach;
                Box(x,bottom,w,h,Alpha(Ink,chatOpen?.94f:.82f));
                Box(x,bottom,3,h,mark);
                TagText(x+13,bottom+3,w-77,21,row.who,14,mark);
                if(row.own)Text(x+w-56,bottom+3,43,21,"TÚ",11,mark,true,TextAnchor.MiddleRight);
                GUI.Label(new Rect(x+13,bottom+24,w-26,h-28),row.line,chatText);
            }
            chatBounds=new Rect(left-5,bottom-5,1250-left,539-bottom);
        }
        int chatLength;
    }
}
