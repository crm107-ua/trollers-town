using UnityEngine;
namespace TT
{
    public sealed class FaceBank:ScriptableObject
    {
        public Mesh[] heads=new Mesh[Cabinet.Count];
        public Material[] faces=new Material[Cabinet.Count];
        public Material[] echoes=new Material[Cabinet.Count];
    }
    public static class Visage
    {
        // Solo queda para las herramientas del banco fotográfico histórico.
        static FaceBank Archive()
        {
#if UNITY_EDITOR
            return UnityEditor.AssetDatabase.LoadAssetAtPath<FaceBank>("Assets/Trollers/Editor/Rostros.asset");
#else
            return null;
#endif
        }
        public static string Skin(int who)=>who switch{
            0=>"CA9176",1=>"B37958",2=>"CE987E",3=>"C68871",4=>"BD8869",5=>"DAA489",6=>"DFAA95",
            7=>"D9A78C",8=>"AD7053",9=>"C38E75",10=>"C38365",11=>"E2AE90",12=>"BF8D70",
            13=>"D0997F",14=>"C49379",15=>"AC7057",16=>"BF8066",_=>"BF8B74"};
        internal static Color Complexion(int who)
        {
            // Derive a common neck and ear tint from unoccluded positions
            // on the existing UVs. Never change the shared photo texture.
            var fallback=Studio.Hex(Skin(who));
            if(who==12)return fallback;
            var bank=Archive();
            if(!bank||!bank.faces[who]||!(bank.faces[who].GetTexture("_BaseMap") is Texture2D map)||!map.isReadable)return fallback;
            var sum=Color.clear;
            float amount=0;
            void Sample(float x,float y,float weight){
                var c=map.GetPixelBilinear(x,y);
                if(c.grayscale<.13f || c.grayscale>.90f || c.b>c.r*1.08f)return;
                sum+=c*weight;
                amount+=weight;
            }
            foreach(float sign in new[]{-1f,1f}){
                for(int i=-1;i<=1;i++){
                    Sample(.5f+sign*.055f,.783f+i*.009f,1);
                    Sample(.5f+sign*.018f,.782f+i*.009f,1);
                    if(who!=5 && who!=8 && who!=14){
                        Sample(.5f+sign*.20f,.455f+i*.008f,.8f);
                        Sample(.5f+sign*.164f,.433f+i*.008f,.7f);
                    }
                }
            }
            if(amount<2)return fallback;
            Color avg=sum/amount;
            avg*=Mathf.Clamp(fallback.grayscale/Mathf.Max(avg.grayscale,.01f),.81f,1.31f);
            avg.a=1;
            return Color.Lerp(fallback,avg,.78f);
        }

        public static void Fit(Transform head,int who,bool phantom)
        {
            var bank=Archive();
            if(!bank||!bank.heads[who])throw new System.Exception("Falta preparar los rostros del gabinete.");
            var skull=Studio.Group(head,Cabinet.Names[who]).gameObject;
            skull.AddComponent<MeshFilter>().sharedMesh=bank.heads[who];
            var r=skull.AddComponent<MeshRenderer>();
            r.sharedMaterial=phantom?bank.echoes[who]:bank.faces[who];
            if(!phantom){
                // Local skin response. Keep shared reference materials intact
                // for the opposite rendering of the Suplente.
                var block=new MaterialPropertyBlock();
                float lift=who==8||who==15||who==17?1.13f:who==2||who==10?1.075f:1f;
                block.SetColor("_BaseColor",new Color(.823f*lift,.828f*lift,.83f*lift,1));
                block.SetColor("_EmissionColor",new Color(.276f*lift,.25f*lift,.235f*lift,1));
                block.SetFloat("_Smoothness",who==5||who==12?.115f:.258f);
                r.SetPropertyBlock(block);
            }else foreach(float side in new[]{-1f,1f})
                Studio.Shape(head,"FFB456",side*.034f,.012f,.094f,.019f,.009f,.009f,1,true);
            if(who==12)Studio.Shape(head,phantom?"34263D":"D12136",0,-.021f,.12f,.067f,.064f,.061f,1);
            if(!phantom)skull.AddComponent<Expression>().Prepare(who);
            Hair.Fit(head,who,phantom);
        }
    }
}
