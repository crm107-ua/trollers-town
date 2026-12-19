using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;

namespace TT
{
    public sealed partial class Friday
    {
        readonly NetState[] standing=new NetState[RoomCapacity];
        readonly Rect[] plates=new Rect[RoomCapacity];
        readonly GUIContent nameContent=new GUIContent();
        GUIStyle nameFont;
        int totalRows;
        RoomEvent latestPlay,previousPlay,lastDeath;
        float eventEpoch,scoreBottom;

        // Snapshots may repeat entire batches. Sequence numbers are scoped to this room.
        void TrackMatch(RoomPacket p)
        {
            if(myState==null)latestPlay=previousPlay=lastDeath=null;
            eventEpoch=Time.unscaledTime-p.Age;
            totalRows=0;
            foreach(var a in p.Players){
                if(totalRows==standing.Length)break;
                int i=totalRows++;
                while(i>0){
                    var b=standing[i-1];
                    if(a.Score<b.Score||a.Score==b.Score&&a.Id>b.Id)break;
                    standing[i]=b;i--;
                }
                standing[i]=a;
            }
            if(p.Events==null)return;
            foreach(var e in p.Events){
                if(e==null||e.Seq<=0||e.Kind<1||e.Kind>4)continue;
                if(e.Kind!=4&&(lastDeath==null||e.Seq>lastDeath.Seq))lastDeath=e;
                if(latestPlay==null||e.Seq>latestPlay.Seq){
                    previousPlay=latestPlay;latestPlay=e;
                }else if(e.Seq<latestPlay.Seq&&(previousPlay==null||e.Seq>previousPlay.Seq))previousPlay=e;
            }
        }

        float MeasureTag(string value,int size)
        {
            if(nameFont==null)nameFont=new GUIStyle(bold){wordWrap=false,richText=false,clipping=TextClipping.Clip};
            nameFont.fontSize=size;
            nameContent.text=value;
            return nameFont.CalcSize(nameContent).x;
        }
        void TagText(float x,float y,float width,float height,string value,int size,Color color)
        {
            while(MeasureTag(value,size)>width&&size>10)size--;
            nameFont.alignment=TextAnchor.MiddleLeft;
            nameFont.normal.textColor=color;
            GUI.Label(new Rect(x,y,width,height),nameContent,nameFont);
        }

        void ScoreHUD()
        {
            const float top=115;
            float age=Time.unscaledTime-eventEpoch;
            float h=27+totalRows*23;
            Box(38,top,274,h,Alpha(Ink,.83f));
            Box(38,top,274,24,Alpha(Slate,.93f));
            Box(38,top,3,24,Mint);
            Text(52,top,126,24,"MARCADOR",12,Ivory);
            Center(199,top,60,24,coOp?"REV.":"CAÍDAS",11,coOp?Mint:Mist);
            Center(260,top,51,24,"PTS",11,Peach);
            for(int i=0;i<totalRows;i++){
                var a=standing[i];
                float y=top+25+i*23;
                bool own=a.Id==myState.Id;
                if(own){Box(38,y,274,22,Alpha(Mint,.11f));Box(38,y,3,22,Mint);}
                float pulse=latestPlay!=null&&a.Id==latestPlay.Source?Exp(-4*Max(0,age-latestPlay.At)):0;
                if(pulse>.005f)Box(38,y,274,22,Alpha(Peach,.29f*pulse));
                if(a.HP<=0){Box(51,y+5,3,12,Red);Box(47,y+9,11,4,Red);}
                else Center(42,y,22,22,(i+1).ToString(),12,own?Mint:Mist);
                bool host=a.Id==roomHost;
                if(host){
                    Box(66,y+3,34,16,Copper);
                    Center(66,y+3,34,16,"HOST",10,Ink);
                }
                TagText(host?104:67,y,host?98:135,22,PlayerName(a),15,own?Mint:a.HP>0?White:Mist);
                Center(199,y,60,22,(coOp?a.Saves:a.Deaths).ToString(),14,coOp?Mint:Mist);
                Center(260,y,51,22,a.Score.ToString(),15+RoundToInt(3*pulse),Peach);
            }
            scoreBottom=top+h+6;
            if(latestPlay==null)return;
            float next=top+h+6;
            if(age-latestPlay.At<6){
                ActionCard(latestPlay,next,age,true);next+=55;
                var prev=latestPlay.Kind==4?lastDeath:previousPlay;
                if(prev!=null&&(prev==lastDeath||age-prev.At<4))ActionCard(prev,next,age,false);
            }else if(lastDeath!=null)ActionCard(lastDeath,next,age,false);
        }

        static string EventPlayer(string nick,int id)=>string.IsNullOrWhiteSpace(nick)?Names[Clamp(id,0,Names.Length-1)]:nick;
        void ActionCard(RoomEvent e,float y,float clock,bool fresh)
        {
            scoreBottom=y+56;
            float t=Max(0,clock-e.At);
            float x=38-12*Exp(-14*t);
            bool revive=e.Kind==4,down=e.Kind==3;
            var accent=revive?Mint:down||e.Target==myState.Id?Red:e.Source==myState.Id?Mint:Orange;
            string source=down?"Infectado":EventPlayer(e.FromNick,e.FromActor);
            string target=e.Kind==2?"Infectado":EventPlayer(e.ToNick,e.ToActor);
            Box(x,y,274,50,Alpha(Ink,fresh?.88f:.76f));
            Box(x,y,3,50,accent);
            Box(x+3,y+49,271*Clamp01(1-t/6),1,Alpha(accent,.72f));
            Diamond(x+16,y+14,6,accent);
            Box(x+15,y+20,2,16,Alpha(accent,.6f));Box(x+16,y+34,8,2,Alpha(accent,.6f));
            TagText(x+29,y+2,166,23,source,15,White);
            TagText(x+29,y+24,166,22,target,14,revive?Mint:Mist);
            Center(x+196,y+3,74,22,revive?"REVIVE":down?"CAÍDA":"BAJA",12,accent);
            Center(x+196,y+24,74,20,revive?"Botiquín":down?"Ataque":e.Gun>=0&&e.Gun<=4?WeaponView.Name(e.Gun):"Combate",12,Mist);
        }

        bool VisibleInRoom(Opponent o)=>o.pivot.gameObject.activeSelf&&o.figure!=null&&
            !Physics.Linecast(cam.transform.position,o.figure.head.position,257,QueryTriggerInteraction.Ignore);

        bool ClearPlate(Rect r,int count)
        {
            float border=Max(0,640/cam.aspect-360);
            if(r.y<10-border||r.yMax>710+border)return false;
            for(int i=0;i<count;i++)if(plates[i].Overlaps(r))return false;
            if(r.xMax<14||r.xMin>1260||r.yMax<21||r.yMin>707)return true;
            if(r.xMin<321&&r.y<scoreBottom)return false;
            if(r.xMin<254&&r.yMax>(coOp?432:382)&&r.y<(coOp?708:589))return false;
            if(r.xMax>960&&(r.y<164||r.yMax>536))return false;
            if(r.y<117&&(toastTime>0||myState.Shield>0)||r.yMax>516&&r.x<878&&r.xMax>402)return false;
            if(coOp&&(intermission>0||shoutTime>0)&&r.y<190&&r.xMax>442&&r.x<838)return false;
            if(r.Overlaps(chatBounds)||r.Overlaps(new Rect(609,329,62,62)))return false;
            return true;
        }

        void NamesHUD()
        {
            int n=0;
            foreach(var o in opponents.Values){
                bool fallen=o.state.HP<=0;
                if(fallen&&!coOp||!fallen&&!o.pivot.gameObject.activeSelf||n==plates.Length)continue;
                Vector3 head=fallen?o.state.Position+Vector3.up*1.14f:o.figure.head.position;
                var p=cam.WorldToViewportPoint(head);
                if(p.z<.1f||p.x<0||p.x>1||p.y<0||p.y>1||!coOp&&!VisibleInRoom(o))continue;
                float px=(p.x-.5f)*Max(1280,720*cam.aspect)+640;
                float py=(.5f-p.y)*Max(720,1280/cam.aspect)+360;
                int size=p.z<23?17:15;
                string value=PlayerName(o.state);
                if(fallen)value+="  ·  "+CeilToInt(Vector3.Distance(player.position,o.state.Position))+" m";
                float w=Clamp(Ceil(MeasureTag(value,size))+35,85,269);
                float y=py-Clamp(143/p.z,9,92)-31;
                Rect best=default;
                float distance=float.MaxValue;
                // Find the closest free slot without covering the reticle, radar or the feed.
                for(int j=0;j<3;j++){
                    float margin=Max(0,360*cam.aspect-640);
                    float left=j==0?10-margin:323,right=j==0?1270+margin:958;
                    float x=Clamp(px-w*.5f,left,right-w);
                    if(j==2)x=px<640?Max(10-margin,604-w):Min(670,1270+margin-w);
                    for(int i=0;i<38;i++){
                        float ty=y+(i%2==0?1:-1)*((i+1)/2)*33;
                        float d=Abs(x+w*.5f-px)+Abs(ty-y);
                        if(d>=distance)break;
                        var r=new Rect(x,ty,w,31);
                        if(!ClearPlate(r,n))continue;
                        distance=d;best=r;break;
                    }
                }
                if(distance==float.MaxValue)continue;
                plates[n++]=best;
                float l=best.x,b=best.y;
                Color ink=fallen?Orange:coOp?Mint:Red;
                Box(l,b,w,28,Alpha(Ink,.91f));
                if(fallen){Box(l+12,b+7,4,14,ink);Box(l+7,b+12,14,4,ink);}
                else Diamond(l+14,b+13,8,ink);
                TagText(l+26,b,w-32,26,value,size,White);
                Box(l,b+26,w*Clamp01(o.state.HP*.01f),2,o.state.Shield>0?Peach:ink);
                if(distance>5&&distance<95&&Abs(px-640)+Abs(py-360)>48)
                    Line(new Vector2(Clamp(px,l+5,l+w-5),py>b?b+28:b),new Vector2(px,py-5),Alpha(ink,.7f),1.4f);
            }
        }
    }
}
