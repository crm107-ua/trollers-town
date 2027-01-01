using System.IO;
using UnityEngine;

namespace TT
{
    // Datos inmutables de Quaternius compartidos por portada, probador y partida.
    public sealed class FigureRig : MonoBehaviour
    {
        internal const int Tracks=22, Count=Tracks+2;
        internal sealed class Clip
        {
            internal readonly Vector3[] hips;
            internal readonly Quaternion[] rotations;

            internal Clip(BinaryReader reader)
            {
                hips=new Vector3[reader.ReadUInt16()];
                rotations=new Quaternion[hips.Length*Tracks];
                for(int frame=0;frame<hips.Length;frame++){
                    hips[frame]=ReadPoint(reader);
                    for(int i=0;i<Tracks;i++)
                        rotations[frame*Tracks+i]=new Quaternion(reader.ReadInt16()/32767f,reader.ReadInt16()/32767f,
                            reader.ReadInt16()/32767f,reader.ReadInt16()/32767f).normalized;
                }
            }

            internal Vector3 Sample(float phase,float weight,Quaternion[] pose,Vector3 start)
            {
                float frame=phase*hips.Length;
                int a=Mathf.Min((int)frame,hips.Length-1), b=a+1==hips.Length?0:a+1;
                float t=frame-a;
                for(int i=0;i<Tracks;i++){
                    var q=Quaternion.LerpUnclamped(rotations[a*Tracks+i],rotations[b*Tracks+i],t);
                    pose[i]=weight>=1?q:Quaternion.LerpUnclamped(pose[i],q,weight);
                }
                var at=Vector3.LerpUnclamped(hips[a],hips[b],t);
                return weight>=1?at:Vector3.LerpUnclamped(start,at,weight);
            }
        }

        static Vector3 ReadPoint(BinaryReader input)=>
            new Vector3(input.ReadInt16(),input.ReadInt16(),input.ReadInt16())*.0001f;

        internal sealed class Library
        {
            internal readonly int[] parent=new int[Count];
            internal readonly Vector3[] rest=new Vector3[Count];
            internal readonly Clip[] clips;
            internal readonly Mesh mesh;
            internal readonly Color32[] inks;
            internal readonly byte[] fabric;

            internal Library(BinaryReader input,string key,Library basis=null)
            {
                int n=input.ReadUInt16(),size=3*input.ReadUInt16();
                var bind=new Matrix4x4[Count];
                for(int i=0;i<Count;i++){
                    parent[i]=input.ReadSByte();
                    rest[i]=new Vector3(input.ReadSingle(),input.ReadSingle(),input.ReadSingle());
                    bind[i]=Matrix4x4.Translate(-rest[i]);
                }
                var xyz=new Vector3[n];
                var normals=new Vector3[n];
                var uv=new Vector2[n];
                var skin=new BoneWeight[n];
                for(int i=0;i<n;i++){
                    xyz[i]=ReadPoint(input);
                    normals[i]=new Vector3(input.ReadSByte(),input.ReadSByte(),input.ReadSByte()).normalized;
                    int a=input.ReadByte(), b=input.ReadByte();
                    float t=input.ReadByte()/255f;
                    skin[i]=new BoneWeight{boneIndex0=a,boneIndex1=b,weight0=1-t,weight1=t};
                    var texel=new Vector2(input.ReadByte(),input.ReadByte());
                    uv[i]=basis==null?texel/255f:(texel+Vector2.one*.5f)/256;
                }
                var tris=new int[size];
                for(int i=0;i<size;i++)tris[i]=input.ReadUInt16();
                clips=basis?.clips??new Clip[6];
                if(basis==null)for(int i=0;i<clips.Length;i++)clips[i]=new Clip(input);
                if(basis!=null){
                    inks=new Color32[input.ReadByte()];
                    for(int i=0;i<inks.Length;i++)
                        inks[i]=new Color32(input.ReadByte(),input.ReadByte(),input.ReadByte(),255);
                    fabric=input.ReadBytes(256*256);
                }
                mesh=new Mesh{name="Quaternius · "+key,vertices=xyz,normals=normals,uv=uv,triangles=tris,
                    boneWeights=skin,bindposes=bind};
            }
        }

        static readonly string[] colors={
            "3061A2","178474","81583E","673D8E","2284B6","DF6623",
            "4F6551","477487","B62E47","5662A2","414C60","3C796D",
            "9B355E","24758A","BF8C2D","658736","A25037","794E64"
        };
        static readonly string[] names={
            "Pelvis","Lumbar","Costillas","Pecho","Cuello","Cabeza",
            "Clavícula I","Húmero I","Radio I","Mano I","Clavícula D","Húmero D","Radio D","Mano D",
            "Muslo I","Tibia I","Pie I","Punta I","Muslo D","Tibia D","Pie D","Punta D",
            "Nudillos I","Nudillos D"
        };
        static Library male,female,limon,roberto,ramon,pepe,robles,oltra,ruben,manuel,martin,stivo,mico,alex,gisbert,maria,juan,ivan,david,ezequiel;

        static Library Outfit(ref Library cached,string resource,string label,Library basis=null)
        {
            basis ??= male;
            if(cached!=null && cached.mesh && cached.clips==basis.clips)return cached;
            using var input=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>(resource).bytes));
            if(input.ReadUInt32()!=0x314D494C)throw new InvalidDataException("Se esperaba LIM1");
            return cached=new Library(input,label,basis);
        }

        static Texture2D Jacket(Library data,bool green,bool badge,bool phantom)
        {
            var colors=(Color32[])data.inks.Clone();
            if(!badge && green)colors[13]=Studio.Hex("6ED164");
            if(phantom)for(int i=0;i<colors.Length;i++)
                colors[i]=Color.Lerp(new Color(.055f,.06f,.13f),new Color(.44f,.42f,.66f),((Color)colors[i]).grayscale);
            var map=new Texture2D(256,256,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp};
            var pixels=map.GetRawTextureData<Color32>();
            for(int i=0;i<pixels.Length;i++)pixels[i]=colors[data.fabric[i]];
            return map;
        }

        static void Load()
        {
            if(male!=null&&male.mesh&&female!=null&&female.mesh)return;
            var asset=Resources.Load<TextAsset>("Anatomia");
            using var input=new BinaryReader(new MemoryStream(asset.bytes));
            if(input.ReadUInt32()!=0x334C4155)throw new InvalidDataException("Se esperaba UAL3");
            male=new Library(input,"M");
            female=new Library(input,"F");
        }

        Material suit;
        Texture2D palette;

        internal Library Bind(Transform[] bones,int id,bool green,bool badge,bool phantom)
        {
            Load();
            var data=id==Cabinet.Eduardo?Outfit(ref limon,"Limon","El Limón"):
                id==Cabinet.Roberto?Outfit(ref roberto,"Roberto","Roberto Bernabeu"):
                id==Cabinet.Ramon?Outfit(ref ramon,"Ramon","Ramón García"):
                id==Cabinet.Pepe?Outfit(ref pepe,"Pepe","Pepe Pastor"):
                id==Cabinet.Robles?Outfit(ref robles,"Robles","Carlos Robles"):
                id==Cabinet.Oltra?Outfit(ref oltra,"Oltra","Jose Alberto Oltra"):
                id==Cabinet.Ruben?Outfit(ref ruben,"Ruben","Rubén Agulló"):
                id==Cabinet.Manuel?Outfit(ref manuel,"Manuel","Manuel Rocamora"):
                id==Cabinet.Martin?Outfit(ref martin,"Martin","Martín Olivares"):
                id==Cabinet.Stivo?Outfit(ref stivo,"Stivo","Stivo Martínez"):
                id==Cabinet.Mico?Outfit(ref mico,"Mico","Carlos Micó"):
                id==Cabinet.Alex?Outfit(ref alex,"Alex","Alex Moltó"):
                id==Cabinet.Alejandro?Outfit(ref gisbert,"Gisbert","Alejandro Gisbert"):
                id==Cabinet.Juan?Outfit(ref juan,"Juan","Juan Lozano"):
                id==Cabinet.Ivan?Outfit(ref ivan,"Ivan","Iván Gabriel Micluti"):
                id==Cabinet.David?Outfit(ref david,"David","David Bernabeu"):
                id==Cabinet.Ezequiel?Outfit(ref ezequiel,"Ezequiel","Ezequiel Díaz"):
                id==Cabinet.Maria?Outfit(ref maria,"Maria","María García",female):male;
            for(int i=0;i<Count;i++){
                int k=data.parent[i];
                bones[i]=Studio.Group(k<0?transform:bones[k],names[i],k<0?data.rest[i]:data.rest[i]-data.rest[k]);
            }
            palette=data.inks!=null?Jacket(data,green,badge,phantom):Uniform(id,green,badge,phantom);
            palette.Apply(false,true);
            suit=new Material(Studio.Paint("FFFFFF")){name="Equipación "+(id+1)};
            suit.SetTexture("_BaseMap",palette);
            suit.SetFloat("_Smoothness",.27f);
            var skin=gameObject.AddComponent<SkinnedMeshRenderer>();
            skin.sharedMesh=data.mesh;
            skin.sharedMaterial=suit;
            skin.bones=bones;
            skin.rootBone=transform;
            skin.quality=SkinQuality.Bone2;
            skin.localBounds=new Bounds(Vector3.up, new Vector3(2.6f,2.6f,2.8f));
            return data;
        }

        // Paleta de entrenamiento. Las coordenadas de la pose T permiten
        // cambiar la equipación sin repetir vértices ni separar submallas.
        static Texture2D Uniform(int id,bool green,bool badge,bool phantom)
        {
            const int width=128,height=256;
            var map=new Texture2D(width,height,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp};
            var pixels=new Color32[width*height];
            Color main=Studio.Hex(colors[id]),dark=Studio.Hex("1C2739"),light=Studio.Hex("F1EEDD");
            Color trim=Studio.Hex(badge?"FAC347":green?"6ED164":"CCD4DA");
            Color skin=Studio.Hex("C78D6E"),hair=Studio.Hex("352C30");
            for(int j=0;j<height;j++)
            for(int i=0;i<width;i++){
                float x=(i+.5f)/width,y=(j+.5f)/132;
                Color c=main;
                if(i>=width-2)c=hair;
                else if(y>1.65f&&x>.72f){
                    float dx=x-.86f,dy=y-1.77f;
                    c=dx*dx+dy*dy<.00052f?hair:light;
                }
                else if(y>1.55f&&x<.116f)c=y>1.71f?hair:skin;
                else if(y<.009f)c=light;
                else if(y<.1f)c=main;
                else if(y<.144f)c=trim;
                else if(y<1.005f)c=dark;
                else if(y<1.025f)c=main*.65f;
                else if(x>.695f)c=dark;
                else if(x>.67f)c=trim;
                else if(x>.42f)c=skin;
                else if(x>.393f)c=dark;
                else if(x>.375f)c=trim;
                else if(y>1.51f&&x<.116f)c=dark;
                else if(y>1.36f+.32f*x)c=dark;
                else if(y>1.333f+.32f*x)c=trim;
                else if(x>.133f&&x<.22f&&y<1.28f)c=main*.66f;
                if(phantom)c=Color.Lerp(new Color(.055f,.06f,.13f),new Color(.44f,.42f,.66f),c.grayscale);
                c.a=1;
                pixels[j*width+i]=c;
            }
            map.SetPixels32(pixels);
            return map;
        }

        void OnDestroy()
        {
            if(suit)Destroy(suit);
            if(palette)Destroy(palette);
        }
    }
}
