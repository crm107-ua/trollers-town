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
        public static string Skin(int who)=>who switch{
            0=>"CA9176",1=>"B37958",2=>"CE987E",3=>"C68871",4=>"BD8869",5=>"DAA489",6=>"DFAA95",
            7=>"D9A78C",8=>"AD7053",9=>"C38E75",10=>"C38365",11=>"E2AE90",12=>"BF8D70",
            13=>"D0997F",14=>"C49379",15=>"AC7057",16=>"BF8066",_=>"BF8B74"};
        public static void Fit(Transform head,int who,bool phantom)
        {
            var bank=Resources.Load<FaceBank>("Rostros");
            if(!bank||!bank.heads[who])throw new System.Exception("Falta preparar los rostros del gabinete.");
            var skull=Studio.Group(head,Cabinet.Names[who]).gameObject;
            skull.AddComponent<MeshFilter>().sharedMesh=bank.heads[who];
            var r=skull.AddComponent<MeshRenderer>();
            r.sharedMaterial=phantom?bank.echoes[who]:bank.faces[who];
            string skin=phantom?"24283C":Skin(who);
            foreach(float side in new[]{-1f,1f}){
                Studio.Shape(head,skin,side*.084f,-.006f,.009f,.023f,.057f,.031f,1,false,false,-side*10);
                Studio.Shape(head,phantom?"292639":"995F51",side*.089f,-.005f,.016f,.011f,.027f,.017f,1);
                if(phantom)Studio.Shape(head,"FFB456",side*.034f,.012f,.094f,.019f,.009f,.009f,1,true);
            }
            if(who==12)Studio.Shape(head,phantom?"34263D":"D12136",0,-.021f,.12f,.067f,.064f,.061f,1);
            if(who==0&&!phantom){
                var cigar=Studio.Group(head,"Puro",new Vector3(-.016f,-.057f,.102f));
                cigar.localRotation=Quaternion.Euler(91,-29,0);
                Studio.Shape(cigar,"68432B",0,.055f,0,.022f,.11f,.022f,2);
                Studio.Shape(cigar,"D29A44",0,.024f,0,.023f,.009f,.023f,2);
                Studio.Shape(cigar,"8B8274",0,.108f,0,.0225f,.014f,.0225f,2);
            }
            if(!phantom)skull.AddComponent<Expression>().Prepare(who);
            Hair.Fit(head,who,phantom);
        }
    }
}
