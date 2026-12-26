using System;
using System.Globalization;
using UnityEngine;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace TT
{
    public sealed partial class Friday
    {
        const string InviteRoot="https://game.trollers.es";
        int inviteRoom,inviteSeed;

#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void TTSetInvite(string link);
        [DllImport("__Internal")] static extern void TTCopyInvite(string link);
#endif

        static void PublishInvite(string link)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            TTSetInvite(link);
#endif
        }

        // Some WebGL hosts do not lock the pointer. The HUD is then a
        // real button too, so pressing it must never fire the weapon.
        Rect InviteArea=>new Rect(1000,coOp?116:78,242,40);
        bool OnInvite(Vector2 screen)
        {
            if(roomNumber<=0||endOfWaves||Cursor.lockState==CursorLockMode.Locked)return false;
            float scale=Mathf.Min(Screen.width/1280f,Screen.height/720f);
            if(scale<=0)return false;
            return InviteArea.Contains(new Vector2(640+(screen.x-Screen.width*.5f)/scale,
                360-(screen.y-Screen.height*.5f)/scale));
        }

        void ShareControl(float x,float y,float width,float height,bool clickable)
        {
            var rect=new Rect(x,y,width,height);
            bool hot=clickable&&rect.Contains(Event.current.mousePosition);
            Box(x,y+3,width,height,Alpha(Ink,.56f));
            Box(x,y,width,height,hot?Ivory:Copper);
            float mid=y+height*.5f, left=x+(clickable?35:18);
            var origin=new Vector2(left,mid);
            Line(origin,origin+new Vector2(14,-8),Ink,2);
            Line(origin,origin+new Vector2(14,8),Ink,2);
            Box(left-3,mid-3,6,6,Ink);
            Box(left+11,mid-11,6,6,Ink);
            Box(left+11,mid+5,6,6,Ink);
            string label="Compartir sala";
#if !UNITY_WEBGL || UNITY_EDITOR
            if(Time.realtimeSinceStartup<shareUntil)label="Enlace copiado";
#endif
            Center(x+36,y,width-79,height,label,clickable?22:17,Ink);
            float key=x+width-(clickable?60:39);
            Box(key,mid-12,26,24,Ink);
            Center(key,mid-12,26,24,"I",16,Ivory);
            if(clickable&&GUI.Button(rect,GUIContent.none,GUIStyle.none)){Sound("click");ShareRoom();}
        }

        static string InviteUrl(int room,int seed,bool coop)
        {
            if(room<1 || room>3 || seed<=0)return string.Empty;
            // A readable path is easier to share in chat and remains short
            // enough for a phone. The legacy query form is still accepted by
            // ParseInvite so old copied links do not break.
            return InviteRoot+"/sala/"+room.ToString(CultureInfo.InvariantCulture)
                +"/"+seed.ToString(CultureInfo.InvariantCulture)+"/"+(coop?"zombis":"versus");
        }

        // Accept the three values in any order, with unrelated tracking keys.
        // Never derive the WebSocket server from a link or a command-line flag.
        static bool ParseInvite(string url,out int room,out int seed,out int mode)
        {
            room=seed=mode=0;
            if(string.IsNullOrEmpty(url) || url.Length>8192)return false;
            if(Uri.TryCreate(url,UriKind.Absolute,out var address))
            {
                string[] path=address.AbsolutePath.Trim('/').Split('/');
                if(path.Length==4 && path[0].Equals("sala",StringComparison.OrdinalIgnoreCase) &&
                   int.TryParse(path[1],NumberStyles.None,CultureInfo.InvariantCulture,out room) &&
                   int.TryParse(path[2],NumberStyles.None,CultureInfo.InvariantCulture,out seed))
                {
                    string kind=path[3].ToLowerInvariant();
                    if(kind=="zombis"||kind=="zombies"||kind=="z"||kind=="coop"||kind=="cooperativo")mode=1;
                    else if(kind=="versus"||kind=="pvp"||kind=="competitiva"||kind=="c")mode=0;
                    else return false;
                    return room>=1 && room<=3 && seed>0;
                }
            }
            int start=url.IndexOf('?'),end=url.IndexOf('#');
            if(start<0 || end>=0 && start>end)return false;
            if(end<0)end=url.Length;
            int found=0;
            foreach(string pair in url.Substring(start+1,end-start-1).Split('&'))
            {
                int eq=pair.IndexOf('=');
                string key=eq<0?pair:pair.Substring(0,eq);
                int flag=key=="sala"?1:key=="partida"?2:key=="modo"?4:0;
                if(flag==0)continue;
                if(eq<0 || (found&flag)!=0 ||
                   !int.TryParse(pair.Substring(eq+1),NumberStyles.None,CultureInfo.InvariantCulture,out int value))return false;
                found|=flag;
                if(flag==1)room=value;
                else if(flag==2)seed=value;
                else mode=value;
            }
            return found==7 && room>=1 && room<=3 && seed>0 && (mode==0 || mode==1);
        }

        void ReadInvite()
        {
            ClearInvite();
            string url=Application.absoluteURL;
#if !UNITY_WEBGL || UNITY_EDITOR
            // A standalone build may receive a quoted URL, or --invite=URL.
            foreach(string arg in Environment.GetCommandLineArgs())
            {
                string link=arg.StartsWith("--invite=",StringComparison.Ordinal)?arg.Substring(9):arg;
                if(!ParseInvite(link,out _,out _,out _))continue;
                url=link;
                break;
            }
#endif
            if(!ParseInvite(url,out int room,out int seed,out int mode))return;
            requestedMode=mode;
            OpenLobby(false);
            // OpenLobby clears the previous session. Set the pending invitation
            // only after it has finished, before any lobby snapshots are read.
            inviteRoom=room;
            inviteSeed=seed;
        }

        void ClearInvite()
        {
            inviteRoom=inviteSeed=0;
        }

        void CopyInvite(int room,int seed,bool coop)
        {
            string link=InviteUrl(room,seed,coop);
            if(link.Length==0){Say("Esta partida ya no está disponible.");return;}
#if UNITY_WEBGL && !UNITY_EDITOR
            // The browser reports asynchronous copy success or shows a selectable link.
            TTCopyInvite(link);
#else
            GUIUtility.systemCopyBuffer=link;
            Say("Enlace de invitación copiado");
#endif
        }
    }
}
