using System;
using UnityEngine;

namespace TT
{
    public sealed partial class Town
    {
        [Serializable] sealed class RoadSigns { public MapSign[] signs=Array.Empty<MapSign>(); }
        [Serializable] sealed class MapSign
        {
            public long id=0;
            public string kind="";
            public float x=0,z=0,ux=0,uz=0,kerb=0;
        }
        // Shared metre frame with the terrain. The OSM points mark crossings and stop
        // lines, so road signs are offset to the right of the direction of traffic.
        public int InstallRoadSigns(BakedTown art)
        {
            var data=Resources.Load<TextAsset>("Senales");
            if(!data)return 0;
            var rows=JsonUtility.FromJson<RoadSigns>(data.text).signs;
            scene=Studio.Group(art.transform,"Ibi · Señales de tráfico");
            font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            mats[0]=new Material(art.windows){name="Señalización · Ibi"};
            mats[0].DisableKeyword("_EMISSION");mats[0].SetColor("_EmissionColor",Color.black);
            mats[0].SetFloat("_Smoothness",.27f);
            int count=0;
            foreach(var sign in rows)
            {
                var heading=P(sign.ux,sign.uz).normalized;
                bool crossing=sign.kind=="crossing";
                var pt=P(sign.x,sign.z)+Vector3.Cross(U,heading)*sign.kerb-heading*(crossing?1.52f:0);
                if(!Physics.Raycast(pt+U*1050,-U,out var hit,2100,1<<8,QueryTriggerInteraction.Ignore))continue;
                if(Physics.CheckSphere(hit.point+U*1.6f,.28f,1,QueryTriggerInteraction.Ignore))continue;
                Frame(hit.point,heading);
                Disk(17,0,-.045f,0,.112f,.103f,.137f);
                Disk(31,0,0,0,.039f,.035f,2.52f);
                Disk(17,0,.11f,0,.045f,.043f,.29f);
                for(int j=0;j<2;j++)Box(18,0,2.19f+.32f*j,.018f,.328f,.041f,.058f);
                if(crossing)CrossingPanel();
                else if(sign.kind=="stop"){
                    PolygonSign(25,8,.385f,-.044f);
                    PolygonSign(47,8,.375f,-.048f);
                    PolygonSign(45,8,.345f,-.052f);
                    Write("STOP",0,2.37f,-.058f,.173f,47);
                }else if(sign.kind=="give_way"){
                    TriangleSign(25,-.046f,.483f);
                    TriangleSign(45,-.05f,.47f);
                    TriangleSign(47,-.054f,.338f);
                }else{
                    Box(46,0,2.37f,-.052f,.56f,.71f,.032f);
                    Box(47,0,2.43f,-.073f,.482f,.508f,.012f);
                    Box(24,0,2.41f,-.093f,.314f,.34f,.014f);
                    Box(47,0,2.46f,-.106f,.261f,.115f,.014f);
                    for(int i=-1;i<=1;i+=2){
                        Box(42,i*.108f,2.297f,-.11f,.039f,.036f,.009f);
                        Box(24,i*.092f,2.216f,-.09f,.057f,.067f,.018f);
                    }
                    Write("BUS",0,2.105f,-.079f,.088f,47);
                }
                count++;
            }
            Flush();
            return count;
        }
        void PolygonSign(int m,int sides,float r,float z)
        {
            float step=2*Mathf.PI/sides;
            Vector3 Corner(int j)=>At(r*Mathf.Cos((j+.5f)*step),2.37f+r*Mathf.Sin((j+.5f)*step),z);
            for(int j=0;j<sides;j++){
                var a=At(0,2.37f,z);
                Quad(m,a,Corner(j+1),Corner(j),a);
                if(m==25)Quad(17,a,Corner(j),Corner(j+1),a);
            }
        }
        void TriangleSign(int m,float z,float r)
        {
            var a=At(0,2.4f-r,z);var b=At(-r*.866f,2.4f+r*.5f,z);var c=At(r*.866f,2.4f+r*.5f,z);
            Quad(m,a,b,c,a);if(m==25)Quad(17,a,c,b,a);
        }
        void CrossingPanel()
        {
            Box(47,0,2.37f,-.061f,.714f,.714f,.034f);
            Box(46,0,2.37f,-.083f,.674f,.674f,.012f);
            var p=At(0,2.674f,-.097f);
            Quad(47,p,At(.312f,2.125f,-.097f),At(-.312f,2.125f,-.097f),p);
            for(int j=-2;j<=2;j++)Box(24,.092f*j,2.163f,-.103f,.059f,.024f,.008f);
            void Stroke(float a,float b,float c,float d,float w)=>Line(24,At(a,b,-.111f),At(c,d,-.111f),w);
            Stroke(-.026f,2.51f,.009f,2.378f,.061f);
            Stroke(.009f,2.389f,-.095f,2.213f,.037f);
            Stroke(.01f,2.38f,.111f,2.219f,.037f);
            Stroke(-.02f,2.488f,-.125f,2.351f,.027f);
            Stroke(-.02f,2.488f,.106f,2.399f,.026f);
            Box(24,-.042f,2.55f,-.114f,.058f,.061f,.018f);
        }
    }
}
