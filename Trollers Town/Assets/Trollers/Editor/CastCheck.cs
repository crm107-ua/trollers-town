using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using Object=UnityEngine.Object;

namespace TT
{
    // One uninterrupted Friday. The test only changes the active actor and
    // exercises the wardrobe; it never completes or settles a project.
    public static class CastCheck
    {
        const BindingFlags Private=BindingFlags.Instance | BindingFlags.NonPublic;
        static T Get<T>(object instance,string key)
        {
            var field=instance.GetType().GetField(key,Private);
            if(field==null) throw new MissingFieldException(instance.GetType().Name,key);
            return (T)field.GetValue(instance);
        }
        static object Call(Cargo c,string method,params object[] args)
        {
            var m=typeof(Cargo).GetMethod(method,Private);
            if(m==null) throw new MissingMethodException("Cargo",method);
            return m.Invoke(c,args);
        }
        static bool Finite(Vector3 v)=>v.sqrMagnitude<1000000000;
        static void Check(bool ok,string requirement,int id=-1)
        {
            if(!ok) throw new InvalidOperationException("A19 · " +
                (Cabinet.Valid(id)? Cabinet.Names[id]+" · ":"") + requirement);
        }
        static void Look(Figure model,FaceBank bank,int index,bool phantom)
        {
            Check(model!=null && model.head && model.root,"raíz y cabeza",index);
            bool face=false;
            foreach(var filter in model.head.GetComponentsInChildren<MeshFilter>(true))
            {
                if(filter.sharedMesh!=bank.heads[index] && filter.GetComponent<Expression>()?.source!=bank.heads[index]) continue;
                var r=filter.GetComponent<MeshRenderer>();
                face=r && r.sharedMaterial==(phantom?bank.echoes[index]:bank.faces[index]);
                if(face) break;
            }
            Check(face,phantom?"el Suplente no usa el rostro de esta persona":"rostro o material incorrecto",index);
            var skin=model.root.GetComponent<SkinnedMeshRenderer>();
            Check(skin && skin.sharedMesh && skin.sharedMesh.vertexCount>300 && skin.sharedMaterial &&
                  skin.sharedMaterial.mainTexture && skin.sharedMaterial.mainTexture.width==512,
                  "falta cuerpo o atlas de vestuario de 512 px",index);
        }

        static void Poses(Figure model,int who,Vector3 grip,Mesh scratch,List<Vector3> samples)
        {
            var skin=model.root.GetComponent<SkinnedMeshRenderer>();
            var bones=skin.bones;
            Check(bones.Length==15 && skin.sharedMesh.bindposes.Length==15,"esqueleto común",who);
            var mesh=skin.sharedMesh;
            Check(skin.quality==SkinQuality.Bone2 && mesh.subMeshCount==1,"coste del cuerpo",who);
            Check(mesh.vertexCount<=9600 && mesh.GetIndexCount(0)<=45000,"presupuesto de malla corporal",who);
            var weights=mesh.boneWeights;
            Check(weights.Length==mesh.vertexCount,"pesos incompletos",who);
            foreach(var w in weights)
                Check(w.weight0>=w.weight1 && w.weight1>=0 && w.weight2==0 && w.weight3==0 &&
                      Mathf.Abs(w.weight0+w.weight1-1)<.0001f,"pesos de articulación",who);
            var root=model.root;
            Vector3 Joint(int i)=>root.InverseTransformPoint(bones[i].position);
            float HeadY()=>root.InverseTransformPoint(model.head.position).y;
            void Observe(string pose)
            {
                for(int k=0;k<bones.Length;k++)
                {
                    if(!bones[k] || !Finite(Joint(k)) || !Finite(bones[k].forward) || Joint(k).sqrMagnitude>5)
                        Check(false,"articulación fuera de rango en "+pose,who);
                }
                foreach(int k in new[]{3,9})
                {
                    float Scale(int joint)=>Vector3.Distance(Joint(joint),Joint(joint+1));
                    Check(Mathf.Abs(Scale(k)-.421f)<.004f && Mathf.Abs(Scale(k+1)-.418f)<.004f &&
                          Mathf.Abs(Scale(k+3)-.304f)<.004f && Mathf.Abs(Scale(k+4)-.267f)<.004f,
                          "longitud de miembro inestable en "+pose,who);
                }
                skin.BakeMesh(scratch);
                scratch.GetVertices(samples);
                Check(samples.Count==skin.sharedMesh.vertexCount,"faltan vértices en "+pose,who);
                foreach(var v in samples)
                    if(!Finite(v) || v.sqrMagnitude>5 || v.y<-.3f)
                        Check(false,"deformación fuera de rango en "+pose,who);
            }
            const float dt=.04f;
            for(int j=0;j<14;j++) model.Animate(dt,0);
            float stand=HeadY();
            Vector3 relaxedL=Joint(8),relaxedR=Joint(14);
            Check(stand>1.56f && stand<1.73f,"altura de cabeza en reposo",who);
            Observe("reposo");
            float leftMin=1, leftMax=-1, rightMin=1,rightMax=-1;
            for(int j=0;j<26;j++)
            {
                model.Animate(dt,3.34f,false,false,Vector3.forward*3.34f);
                leftMin=Mathf.Min(leftMin,Joint(5).z);
                leftMax=Mathf.Max(leftMax,Joint(5).z);
                rightMin=Mathf.Min(rightMin,Joint(11).z);
                rightMax=Mathf.Max(rightMax,Joint(11).z);
            }
            Check(leftMax-leftMin>.46f && rightMax-rightMin>.46f,"paso alterno",who);
            Observe("marcha");
            float heel=0;
            for(int j=0;j<20;j++)
            {
                model.Animate(dt,6,false,false,new Vector3(1,0,5.91f),false,12);
                heel=Mathf.Max(heel,Mathf.Max(Joint(5).y,Joint(11).y));
            }
            Check(heel>.23f,"elevación al correr",who);
            Observe("carrera");
            for(int j=0;j<9;j++) model.Animate(dt,3,false,false,Vector3.forward*3,true,-15);
            Check(Joint(5).y>.145f && Joint(11).y>.145f,"despegue de ambos pies",who);
            Observe("salto");
            for(int j=0;j<20;j++) model.Animate(dt,0,false,true);
            Check(stand-HeadY()>.24f && stand-HeadY()<.55f && Joint(5).z>.24f && Joint(11).z>.24f,
                "flexión de caderas al sentarse",who);
            Observe("banco");
            model.loadPoint=grip;
            for(int j=0;j<22;j++) model.Animate(dt,0,true);
            Vector3 a=Joint(8),b=Joint(14);
            var centre=root.InverseTransformPoint(grip);
            Check(a.z>relaxedL.z+.14f && b.z>relaxedR.z+.14f && a.x<centre.x && b.x>centre.x &&
                  Vector3.Distance(a,centre)<.43f && Vector3.Distance(b,centre)<.43f,"agarre con ambas manos",who);
            Observe("portavasos");
        }

        // Mover una figura aislada para activar los anclajes sin desplazar
        // al jugador. La capa del probador proporciona un suelo plano.
        static void Locomotion()
        {
            const int who=5;
            var model=new Figure(null,who);
            var root=model.root;
            try
            {
                root.gameObject.layer=10;
                var b=root.GetComponent<SkinnedMeshRenderer>().bones;
                foreach(int hz in new[]{30,60,120})
                {
                    float dt=1f/hz;
                    var stride=new Stride();
                    foreach(float speed in new[]{1.5f,2.44f,Stride.WalkSpeed,5.8f,Stride.RunSpeed,0f})
                    {
                        int contacts=0;
                        int supports=0;
                        float bendSum=0;
                        float forward=0,back=0;
                        float hipSway=0,chestSway=0,hipRoll=0;
                        int loaded=0;
                        float lag=0;
                        float minHead=3,maxHead=0,minChest=3,maxChest=0;
                        float minFlex=90,maxFlex=-90;
                        for(int j=0;j<2*hz;j++)
                        {
                            var velocity=stride.Step(Vector3.forward*speed,dt,true,false);
                            var previous=b[11].position;
                            float hip=b[1].position.y;
                            float hipYaw=Mathf.DeltaAngle(0,b[1].localEulerAngles.y);
                            float chestYaw=Mathf.DeltaAngle(0,b[0].localEulerAngles.y);
                            root.position+=velocity*dt;
                            model.Animate(dt,velocity.magnitude,false,false,velocity);
                            float rise=Mathf.Abs(b[1].position.y-hip)*hz;
                            Check(rise<3 && b[1].position.y>.78f,"salto de pelvis al cambiar de ritmo",who);
                            if(j<hz || speed==0)continue;
                            Check(rise<(speed<3?.8f:1.8f),"tirón vertical en apoyo",who);
                            var chest=(b[6].position+b[12].position)*.5f;
                            float headY=model.head.position.y;
                            minHead=Mathf.Min(minHead,headY);
                            maxHead=Mathf.Max(maxHead,headY);
                            minChest=Mathf.Min(minChest,chest.y);
                            maxChest=Mathf.Max(maxChest,chest.y);
                            float flex=Mathf.DeltaAngle(0,b[0].localEulerAngles.x);
                            minFlex=Mathf.Min(minFlex,flex);
                            maxFlex=Mathf.Max(maxFlex,flex);
                            Check(Mathf.Abs(model.head.right.y)<.012f,"ladeo de cabeza en recta",who);
                            // Área orientada del ciclo de giro. Es cero si el
                            // pecho invierte el giro a la vez que la pelvis.
                            lag+=chestYaw*Mathf.DeltaAngle(hipYaw,b[1].localEulerAngles.y)
                                -hipYaw*Mathf.DeltaAngle(chestYaw,b[0].localEulerAngles.y);
                            if(speed==1.5f){
                                for(int i=0;i<2;i++){
                                    var ankle=b[5+6*i].position;
                                    if(ankle.y>.087f || Mathf.Abs(ankle.z-root.position.z)>.05f)continue;
                                    float side=i==0?-1:1;
                                    Check(side*b[1].localPosition.x>.03f && side*(chest.x-root.position.x)>.012f,
                                        "peso fuera del lado de apoyo",who);
                                    loaded|=1<<i;
                                }
                            }
                            hipSway=Mathf.Max(hipSway,Mathf.Abs(b[1].position.x-root.position.x));
                            chestSway=Mathf.Max(chestSway,Mathf.Abs(chest.x-root.position.x));
                            hipRoll=Mathf.Max(hipRoll,Mathf.Abs(Mathf.DeltaAngle(0,b[1].localEulerAngles.z)));
                            float swing=b[14].position.z-b[8].position.z;
                            forward=Mathf.Max(forward,swing);
                            back=Mathf.Min(back,swing);
                            var foot=b[11].position;
                            // Un ciclo suave también puede mantener las rodillas
                            // encogidas. Medir cuando el peso pasa sobre el pie.
                            if(foot.y<.087f && Mathf.Abs(foot.z-b[9].position.z)<.06f){
                                bendSum+=Vector3.Angle(b[10].position-b[9].position,foot-b[10].position);
                                supports++;
                            }
                            if(previous.y<.087f && foot.y<.087f){
                                contacts++;
                                Check(Mathf.Abs(foot.z-previous.z)<.004f,"deslizamiento en apoyo plano",who);
                            }
                        }
                        if(speed==0)
                            Check(b[5].position.y<.09f && b[11].position.y<.09f,"pies al detenerse",who);
                        else {
                            if(speed==1.5f)Check(loaded==3,"falta transferencia bilateral",who);
                            Check(lag>35,"giro de hombros sin retardo",who);
                            Check(maxFlex-minFlex>.45f,"tronco rígido durante la pisada",who);
                            Check(maxHead-minHead>.005f && maxHead-minHead<maxChest-minChest,
                                "cabeza fija o sin amortiguación",who);
                            Check(forward>.18f && back<-.18f,"balanceo alterno de brazos",who);
                            Check(hipRoll>2.7f && hipRoll<5.5f && hipSway>.018f && chestSway<hipSway*.7f,
                                "pelvis inmóvil o tronco solidario con la pelvis",who);
                            if(hz>=60)Check(contacts>0,"falta apoyo plano",who);
                            if(hz>=60 && speed<=Stride.WalkSpeed){
                                float limit=speed<3?20:38;
                                Check(supports>0 && bendSum/supports<limit,"rodilla encogida durante el apoyo",who);
                            }
                        }
                    }
                }
            }
            finally { Object.Destroy(root.gameObject); }
        }

        [MenuItem("Trollers/Pruebas/A19 · Cambio de gabinete en Play")]
        public static void CheckInEditor()=>Debug.Log(Run());
        public static string Run()
        {
            Check(Application.isPlaying,"abre Viernes en Play Mode");
            var g=Object.FindAnyObjectByType<Friday>();
            Check(g && g.enabled,"falta la escena Viernes");
            var bank=Resources.Load<FaceBank>("Rostros");
            Check(bank && bank.heads!=null && bank.faces!=null && bank.echoes!=null &&
                bank.heads.Length==18 && bank.faces.Length==18 && bank.echoes.Length==18,"banco de 18 rostros incompleto");
            for(int i=0;i<18;i++)
                Check(bank.heads[i] && bank.heads[i].vertexCount>30 && bank.faces[i] &&
                    bank.faces[i].mainTexture && bank.echoes[i] && bank.echoes[i]!=bank.faces[i],
                    "malla, textura facial o material del doble",i);
            int priorRole=Get<int>(g,"role");
            var scratch=new Mesh{name="Comprobación de poses"};
            var samples=new List<Vector3>(5000);
            try
            {
                g.StartRun(2712,0,false,true);
                var n=g.n;
                var cargo=g.cargo;
                var shadows=g.shadows;
                var player=g.player;
                // The same forced apparition used for testing the torch. It is
                // kept alive through every recast without advancing threat time.
                g.Warp(Friday.Points[3]+new Vector3(0,.05f,-5),180);
                Physics.SyncTransforms();
                shadows.Double(true);
                Check(shadows.seen,"no aparece el doble");
                var original=Get<Figure>(shadows,"other").root;
                Vector3 doubleAt=original.position;
                Quaternion doubleTurn=original.rotation;
                int order=Get<int>(cargo,"targetOrder");
                var bag=Get<Parcel[]>(cargo,"bags")[order];
                var cups=Get<Parcel[]>(cargo,"trays")[order];
                g.Warp(Friday.Points[1]+new Vector3((order-1)*1.65f,.06f,-1.62f));
                Call(cargo,"Grab",bag);
                Call(cargo,"Inventory");
                Call(cargo,"Grab",cups);
                Vector3 grip=(Vector3)Call(cargo,"GripPoint");
                cups.GetComponent<Rigidbody>().position=grip;
                Physics.SyncTransforms();
                Check(cargo.RunningOrder && cargo.HeldPosition.HasValue,"pedido K inicial");
                n.Tick(37,false,true,false,false,true,false);
                n.health=83; n.sanity=64; n.energy=73;
                n.Drink(); n.BreakItem();
                string id=n.id, clock=n.clock;
                var money=n.cash;
                var at=player.position;
                var facing=player.rotation;
                var health=n.health;
                var stats=(n.energy,n.sanity,n.hunger,n.thirst,n.fatigue,n.bladder,n.drift,n.drinks);
                for(int pass=1;pass<=18;pass++)
                {
                    int i=pass%18;
                    Check(g.SwitchActor(i),"selección rechazada",i);
                    Check(g.n==n && n.actor==i && n.id==id && n.seed==2712 && n.clock==clock && n.minutes==18.5f &&
                        n.stage==0 && !n.ended && n.paid==0 && n.health==health && n.cash==money &&
                        stats==(n.energy,n.sanity,n.hunger,n.thirst,n.fatigue,n.bladder,n.drift,n.drinks),
                        "se ha modificado la noche o el estado personal",i);
                    Check(g.player==player && Vector3.Distance(player.position,at)<.001f &&
                        Quaternion.Angle(player.rotation,facing)<.1f && g.ThirdPerson,"posición, giro o cámara",i);
                    Check(g.cargo==cargo && cargo.RunningOrder && Get<Parcel>(cargo,"carried")==cups &&
                        Array.IndexOf(Get<Parcel[]>(cargo,"pack"),bag)>=0 && cargo.HeldPosition.HasValue &&
                        Vector3.Distance(cargo.HeldPosition.Value,grip)<.003f,"ha cambiado el pedido o la mochila",i);
                    Check(g.shadows==shadows && shadows.seen,"se ha perdido el director o la aparición",i);
                    Figure model=Get<Figure>(g,"avatar"), echo=Get<Figure>(shadows,"other");
                    Check(Vector3.Distance(echo.root.position,doubleAt)<.001f &&
                          Quaternion.Angle(echo.root.rotation,doubleTurn)<.1f,"se ha desplazado el Suplente",i);
                    Look(model,bank,i,false);
                    Look(echo,bank,i,true);
                    Poses(model,i,grip,scratch,samples);
                }
                Locomotion();
                return "OK A19 · 18 avatares y sus 18 dobles · 108 poses inspeccionadas · locomoción a 30, 60 y 120 Hz · misma partida, reloj, posición, cámara, mochila y portavasos · sin cobro.";
            }
            finally
            {
                Object.Destroy(scratch);
                typeof(Friday).GetField("role",Private)?.SetValue(g,priorRole);
                g.Title();
            }
        }
    }
}
