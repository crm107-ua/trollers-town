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
        const string InviteRoot="https://game.trollers.es/";
        int inviteRoom,inviteSeed;

#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void TTCopyInvite(string link);
#endif

        static string InviteUrl(int room,int seed,bool coop)
        {
            if(room<1 || room>3 || seed<=0)return string.Empty;
            return InviteRoot+"?sala="+room.ToString(CultureInfo.InvariantCulture)
                +"&partida="+seed.ToString(CultureInfo.InvariantCulture)+"&modo="+(coop?"1":"0");
        }

        // Accept the three values in any order, with unrelated tracking keys.
        // Never derive the WebSocket server from a link or a command-line flag.
        static bool ParseInvite(string url,out int room,out int seed,out int mode)
        {
            room=seed=mode=0;
            if(string.IsNullOrEmpty(url) || url.Length>8192)return false;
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
                if(!link.StartsWith(InviteRoot+"?",StringComparison.OrdinalIgnoreCase))continue;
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
