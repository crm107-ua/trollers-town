using System.Collections.Generic;
using UnityEngine;
using static TT.Studio;

namespace TT
{
    // Una sola textura de paleta y una malla por variante, compartidas entre partidas.
    sealed class SupplyModels
    {
        readonly Dictionary<int, Mesh> meshes = new Dictionary<int, Mesh>();
        readonly List<Vector3> vertices = new List<Vector3>(420);
        readonly List<Vector2> uv = new List<Vector2>(420);
        readonly List<int> indices = new List<int>(640);
        readonly Texture2D palette;
        public readonly Material material;

        public SupplyModels()
        {
            palette = new Texture2D(32, 1, TextureFormat.RGBA32, false) {
                name = "Provisiones", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp
            };
            string[] colors = { "FAECD3","25303E","C7D6DA","BF3D35","79AC45","743D28","F7C555","EF9D4F","593726" };
            for (int i=0;i<colors.Length;i++) palette.SetPixel(i,0,Hex(colors[i]));
            foreach (var r in Recipe.All) palette.SetPixel(12+(int)r.id,0,Hex(r.color));
            palette.Apply(false,true);
            material = new Material(Paint("FFFFFF")) { name="Provisiones", mainTexture=palette };
        }

        public void Dispose()
        {
            foreach (Mesh mesh in meshes.Values) Object.Destroy(mesh);
            Object.Destroy(material);
            Object.Destroy(palette);
        }

        void Face(Vector3 a, Vector3 b, Vector3 c, Vector3 d, int color)
        {
            int k=vertices.Count;
            vertices.Add(a); vertices.Add(b); vertices.Add(c); vertices.Add(d);
            for(int i=0;i<4;i++) uv.Add(new Vector2((color+.5f)/32,.5f));
            indices.Add(k);indices.Add(k+1);indices.Add(k+2);
            if(c!=d){indices.Add(k);indices.Add(k+2);indices.Add(k+3);}
        }

        // Las medidas de las piezas se expresan en centímetros.
        void Block(int color,float x,float y,float z,float w,float h,float d)
        {
            var p=new Vector3(x-w/2,y-h/2,z-d/2)*.01f;
            Vector3 a=Vector3.right*(w*.01f), b=Vector3.up*(h*.01f), c=Vector3.forward*(d*.01f);
            Face(p,p+b,p+b+a,p+a,color); Face(p+c,p+c+a,p+c+a+b,p+c+b,color);
            Face(p,p+c,p+c+b,p+b,color); Face(p+a,p+a+b,p+a+b+c,p+a+c,color);
            Face(p+b,p+b+c,p+b+c+a,p+b+a,color); Face(p,p+a,p+a+c,p+c,color);
        }
        void Tube(int color,float y,float height,float radius,float top)
        {
            Vector3 low=Vector3.up*((y-height/2)*.01f), high=low+Vector3.up*(height*.01f);
            Vector3 a=Vector3.right*.01f;
            for(int i=1;i<=10;i++)
            {
                float angle=i*(Mathf.PI/5);
                var b=new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle))*.01f;
                Face(low+a*radius,high+a*top,high+b*top,low+b*radius,color);
                Face(high,high+b*top,high+a*top,high+a*top,color);
                Face(low,low+a*radius,low+b*radius,low+b*radius,color);
                a=b;
            }
        }

        public Mesh Get(Provision item)
        {
            Product id=item.recipe.id;
            int key=(int)id*2+(item.Empty?1:0);
            if(meshes.TryGetValue(key,out var result))return result;
            vertices.Clear();uv.Clear();indices.Clear();
            int accent=12+(int)id;
            if(item.Empty && !item.recipe.drink)
            {
                if(id==Product.Pizza){
                    Block(8,0,0,0,19,2,18);Block(0,0,1,0,19,.4f,18);Block(accent,0,1.3f,0,11,.3f,7);
                }else if(id==Product.Gum){
                    Block(accent,0,0,0,9,1,4);Block(0,4,.7f,0,2,.4f,4);
                }else{
                    bool foil=item.Material==Packaging.Paper;
                    int c=foil?2:accent;
                    float w=id==Product.Chocolate?9:13;
                    Block(c,0,0,0,w,.8f,foil?8:12);Block(foil?0:2,0,.5f,0,5,.6f,7);
                    Block(c,-w*.46f,.4f,0,1,2,8);Block(c,w*.46f,.4f,0,1,2,8);
                }
            }
            else switch(id)
            {
                case Product.Water:
                    Tube(accent,-1,18,4,4);Tube(2,9,2,4,2);Tube(1,11,2,2,2);
                    Tube(0,0,6,4.1f,4.1f);Tube(accent,0,2,4.2f,4.2f);break;
                case Product.Wine: case Product.LargeBeer:
                    Tube(accent,-3,21,4,4);Tube(accent,9,3,4,1.6f);Tube(accent,14,7,1.6f,1.6f);
                    Tube(0,-2,9,4.1f,4.1f);Tube(accent,0,2,4.2f,4.2f);
                    Tube(item.Empty?1:7,17.4f,1,1.9f,1.9f);break;
                case Product.Shot: case Product.Cazalla:
                    Tube(2,0,6,2,2.7f);Tube(accent,-2,1.3f,2.4f,2.4f);
                    if(!item.Empty) Tube(id==Product.Shot?7:0,3.1f,.2f,2.5f,2.5f);break;
                case Product.SummerWine: case Product.Coffee: case Product.Mix:
                    Tube(0,0,13,3.8f,5);Tube(accent,0,7,4.4f,4.9f);
                    Tube(1,6.7f,1,5.2f,5.2f);
                    if(!item.Empty) Tube(id==Product.Coffee?5:7,7.3f,.2f,4.6f,4.6f);
                    if(id==Product.Mix) Block(0,2,9,0,.7f,6,.7f);
                    break;
                case Product.Radler: case Product.Cola: case Product.Monster: case Product.Beer:
                    float h=id==Product.Monster?18:14;
                    Tube(id==Product.Monster?1:accent,0,h,3.9f,3.9f);
                    Tube(2,h/2,.7f,4,4); Tube(2,-h/2,.7f,4,4);
                    if(id==Product.Monster)
                        for(int i=-1;i<=1;i++)Block(accent,i*1.35f,.2f,-3.78f,.65f,10-i*2,.5f);
                    else {Tube(0,1,3,4,4);Tube(id==Product.Beer?5:0,-3,1,4,4);}
                    Block(item.Empty?1:0,0,h/2+.42f,-1,1.8f,.3f,2.4f);break;
                case Product.Sandwich:
                    Block(7,0,-2.5f,0,23,3,8);Block(4,0,-.8f,0,24,1,9);
                    Block(3,0,.2f,0,22,1.5f,8);Block(accent,0,2.6f,0,23,3.6f,8);
                    Block(0,-6,0,0,7,9,9);break;
                case Product.Kebab:
                    Tube(0,0,20,3.7f,5);Tube(accent,-4,12,3.9f,4.8f);
                    Block(4,0,10,0,8,2,7);Block(5,1,11,1,5,2,4);Block(3,-2,11,-2,3,2,3);break;
                case Product.Pizza:
                    Block(0,0,-1,0,18,2,18);
                    for(int i=0;i<4;i++)Block(6,0,.5f,6-i*4,16-i*3.6f,1.3f,4);
                    Block(7,0,1,7,17,2,3);
                    Block(3,-3,1.3f,3,3,.5f,3);Block(3,2,1.3f,1,3,.5f,3);Block(3,0,1.3f,-3,3,.5f,3);break;
                case Product.Chocolate:
                    Block(accent,0,-2,0,8,12,2);Block(2,0,4,0,8,1,2);
                    for(int i=-1;i<=1;i++)Block(8,i*2.5f,6,0,2.3f,4,1.6f);break;
                case Product.Chips:
                    Block(accent,0,0,0,12,16,5);Block(3,0,1,0,12.2f,6,5.2f);
                    Block(0,0,1,-2.8f,6,2,.4f);Block(6,0,8,0,13,1,2);Block(6,0,-8,0,13,1,2);break;
                default:
                    Block(accent,0,0,0,10,5,2);Block(0,0,0,0,4,5.2f,2.2f);
                    Block(2,4,0,0,2.3f,5,2.1f);break;
            }
            result=new Mesh {name=item.recipe.name};
            result.SetVertices(vertices);result.SetUVs(0,uv);result.SetTriangles(indices,0);
            result.RecalculateNormals();result.UploadMeshData(true);
            meshes.Add(key,result);
            return result;
        }
    }
}
