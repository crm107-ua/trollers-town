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
        static SkinnedMeshRenderer Look(Figure model,int index)
        {
            Check(model!=null && model.head && model.root,"raíz y cabeza",index);
            var skin=model.root.GetComponent<SkinnedMeshRenderer>();
            Check(skin && skin.sharedMaterial && skin.sharedMaterial.GetTexture("_BaseMap") &&
                model.root.GetComponentsInChildren<Renderer>(true).Length==1,"una única superficie vestida",index);
            var mesh=skin.sharedMesh;
            if(index==Cabinet.Eduardo)
                Check(mesh && mesh.name.Contains("El Limón") &&
                    skin.sharedMaterial.GetTexture("_BaseMap").width==256,"traje de Formación",index);
            if(index==Cabinet.Roberto)
                Check(mesh && mesh.name.Contains("Roberto Bernabeu") &&
                    skin.sharedMaterial.GetTexture("_BaseMap").width==256,"camisa de Formación",index);
            if(index==Cabinet.Ramon)
                Check(mesh && mesh.name.Contains("Ramón García") &&
                    skin.sharedMaterial.GetTexture("_BaseMap").width==256,"abrigo de Formación",index);
            if(index==Cabinet.Pepe)
                Check(mesh && mesh.name.Contains("Pepe Pastor") &&
                    skin.sharedMaterial.GetTexture("_BaseMap").width==256,"americana de Formación",index);
            if(index==Cabinet.Robles)
                Check(mesh && mesh.name.Contains("Carlos Robles") &&
                    skin.sharedMaterial.GetTexture("_BaseMap").width==256,"rayas de Formación",index);
            if(index==Cabinet.Oltra)
                Check(mesh && mesh.name.Contains("Jose Alberto Oltra") &&
                    skin.sharedMaterial.GetTexture("_BaseMap").width==256,"mascarilla de Formación",index);
            if(index==Cabinet.Ruben)
                Check(mesh && mesh.name.Contains("Rubén Agulló") &&
                    skin.sharedMaterial.GetTexture("_BaseMap").width==256,"sudadera de Formación",index);
            if(index==Cabinet.Manuel)
                Check(mesh && mesh.name.Contains("Manuel Rocamora") &&
                    skin.sharedMaterial.GetTexture("_BaseMap").width==256,"gorra de Formación",index);
            if(index==Cabinet.Martin)
                Check(mesh && mesh.name.Contains("Martín Olivares") &&
                    skin.sharedMaterial.GetTexture("_BaseMap").width==256,"malla y atlas de Martín Olivares",index);
            if(index==Cabinet.Stivo)
                Check(mesh && mesh.name.Contains("Stivo Martínez") &&
                    skin.sharedMaterial.GetTexture("_BaseMap").width==256,"sudadera gris de Formación",index);
            if(index==Cabinet.Mico)
                Check(mesh && mesh.name.Contains("Carlos Micó") &&
                    skin.sharedMaterial.GetTexture("_BaseMap").width==256,"sudadera SCORPIUM de Formación",index);
            if(index==Cabinet.Alex)
                Check(mesh && mesh.name.Contains("Alex Moltó") &&
                    skin.sharedMaterial.GetTexture("_BaseMap").width==256,"melena rizada de Formación",index);
            if(index==Cabinet.Alejandro)
                Check(mesh && mesh.name.Contains("Alejandro Gisbert") &&
                    skin.sharedMaterial.GetTexture("_BaseMap").width==256,"traje de arlequín de Formación",index);
            if(index==Cabinet.Ezequiel)
                Check(mesh && mesh.name.Contains("Ezequiel Díaz") &&
                    skin.sharedMaterial.GetTexture("_BaseMap").width==256,"gafas y barba de Formación",index);
            if(index==Cabinet.David)
                Check(mesh && mesh.name.Contains("David Bernabeu") &&
                    skin.sharedMaterial.GetTexture("_BaseMap").width==256,"camisa y bigote de Formación",index);
            if(index==Cabinet.Ivan)
                Check(mesh && mesh.name.Contains("Iván Gabriel Micluti") &&
                    skin.sharedMaterial.GetTexture("_BaseMap").width==256,"barba y tupé de Formación",index);
            if(index==Cabinet.Juan)
                Check(mesh && mesh.name.Contains("Juan Lozano") &&
                    skin.sharedMaterial.GetTexture("_BaseMap").width==256,"conjunto de Formación",index);
            if(index==Cabinet.Maria)
                Check(mesh && mesh.name.Contains("María García") &&
                    skin.sharedMaterial.GetTexture("_BaseMap").width==256,"conjunto femenino de Formación",index);
            var bones=skin.bones;
            Check(mesh && mesh.vertexCount<=8000 && mesh.subMeshCount==1 && mesh.GetIndexCount(0)<=46500 &&
                skin.quality==SkinQuality.Bone2 && bones.Length==24 && mesh.bindposeCount==24 &&
                bones[22].parent==bones[9] && bones[23].parent==bones[13] &&
                model.head==bones[5] && model.body==bones[2],"presupuesto del avatar y esqueleto",index);
            int left=0,right=0;
            foreach(var w in mesh.boneWeights){
                if(w.boneIndex0==22)left++;
                if(w.boneIndex0==23)right++;
                Check(w.boneIndex0>=0 && w.boneIndex0<bones.Length && w.boneIndex1>=0 && w.boneIndex1<bones.Length &&
                    Mathf.Abs(w.weight0+w.weight1-1)<.0001f && w.weight0>=w.weight1 && w.weight1>=0,
                    "pesos de piel",index);
            }
            Check(left>0 && right>0,"faltan dedos asociados a los nudillos",index);
            foreach(int i in new[]{7,8,11,12,14,15,18,19}){
                float length=bones[i+1].localPosition.magnitude;
                Check(i<14?length>.20f&&length<.32f:length>.36f&&length<.5f,"longitud del segmento "+i,index);
            }
            return skin;
        }

        static void Poses(Figure model,int who,Vector3 grip,Mesh scratch,List<Vector3> samples)
        {
            var skin=model.root.GetComponent<SkinnedMeshRenderer>();
            var bones=skin.bones;
            Vector3 Local(int i)=>model.root.InverseTransformPoint(bones[i].position);
            model.loadPoint=grip;
            for(int state=0;state<6;state++){
                float speed=state==1?1.5f:state==2?Stride.RunSpeed:0;
                for(int f=0;f<36;f++)
                    model.Animate(1f/60,speed,state==5,state==4,Vector3.forward*speed,state==3);
                skin.BakeMesh(scratch);
                scratch.GetVertices(samples);
                Check(samples.Count==skin.sharedMesh.vertexCount,"faltan vértices en pose "+state,who);
                float low=10,high=-10;
                foreach(var v in samples){
                    Check(Finite(v)&&Mathf.Abs(v.x)<1.25f&&Mathf.Abs(v.z)<1.5f,"deformación en pose "+state,who);
                    low=Mathf.Min(low,v.y);
                    high=Mathf.Max(high,v.y);
                }
                Check(low>-.22f && high<2.15f,"límites verticales en pose "+state,who);
                if(state==0){
                    Check(high>1.61f && high<1.92f && Mathf.Abs(low)<.1f,"estatura y apoyo",who);
                    foreach(int arm in new[]{7,11}){
                        var elbow=Local(arm+1)-Local(arm);
                        var wrist=Local(arm+2)-Local(arm);
                        Check(elbow.y<-.205f && Mathf.Abs(elbow.z)<.09f &&
                            wrist.y<-.43f && Mathf.Abs(wrist.x)<.16f,
                            "caída natural del brazo en reposo",who);
                    }
                }
                if(state==3)Check(low>.02f,"salto",who);
                if(state==4)Check(Local(0).y<.68f && Local(15).z>Local(14).z+.30f,"postura sentada",who);
                if(state==5)foreach(int i in new[]{9,13})
                    Check(Local(i).z>.16f && Vector3.Distance(bones[i].position,grip)<.49f,"alcance del portavasos",who);
            }
        }

        static void Transitions(Figure model,Transform[] bones,int hz,int who)
        {
            float dt=1f/hz;
            for(int j=0;j<hz;j++)model.Animate(dt,0);
            float Bend(int i)=>Quaternion.Angle(Quaternion.identity,bones[i].localRotation);
            var held=model.root.TransformPoint(-.04f,1.35f,.577f);
            for(int j=0;j<hz*2;j++){
                var head=bones[5].rotation;
                var neck=bones[4].rotation;
                var left=bones[9].rotation;
                var right=bones[13].rotation;
                bool carrying=j<hz;
                float gaze=j<hz/2?32:carrying?-23:0;
                model.loadPoint=carrying?held:(Vector3?)null;
                model.Animate(dt,0,carrying,false,default,false,gaze);
                Check(Quaternion.Angle(head,bones[5].rotation)<dt*270 &&
                      Quaternion.Angle(neck,bones[4].rotation)<dt*220,
                      "cambio brusco de mirada a "+hz+" Hz",who);
                Check(Quaternion.Angle(left,bones[9].rotation)<dt*800 &&
                      Quaternion.Angle(right,bones[13].rotation)<dt*800,
                      "giro brusco de muñeca al coger o soltar a "+hz+" Hz",who);
                if(j==hz/2-1)Check(bones[5].forward.y<-.18f,"la mirada no baja",who);
                if(j==hz-1){
                    Check(bones[5].forward.y>.09f,"la mirada no sube",who);
                    Check(Bend(22)>25 && Bend(23)>25 && Bend(9)<45 && Bend(13)<45,
                          "cierre de dedos y alineación de muñecas",who);
                }
            }
            Check(Bend(22)<1 && Bend(23)<1,"dedos aún cerrados tras soltar",who);
        }

        // Tres marcas de la suela ya deformada. Medir el mismo punto en
        // ambos instantes aunque el contacto pase del talón a la puntera.
        struct Support
        {
            Vector3 heel,ball,tip;
            bool touching,landed,pushed;
            float slip,time;

            public void Sample(List<Vector3> v,int start,Matrix4x4 space,float dt,bool steady,int who,
                               bool steps=false)
            {
                Vector3 Mark(int i){
                    var point=space.MultiplyPoint3x4((v[start+i]+v[start+i+1])*.5f);
                    if(steps)point.y-=Tread(point.z);
                    return point;
                }
                var h=Mark(0);
                var b=Mark(70);
                var t=Mark(90);
                float low=Mathf.Min(h.y,Mathf.Min(b.y,t.y));
                Check(low>-.012f,"suela bajo el suelo",who);
                bool down=low<.01f && steady;
                if(down && touching){
                    float dh=h.y+heel.y,db=b.y+ball.y,dtip=t.y+tip.y;
                    var delta=dh<db && dh<dtip?h-heel:db<dtip?b-ball:t-tip;
                    slip+=Mathf.Sqrt(delta.x*delta.x+delta.z*delta.z);
                    time+=dt;
                }
                if(down){
                    if(h.y<.01f && b.y>.025f)landed=true;
                    if(h.y>.07f && Mathf.Min(b.y,t.y)<.01f)pushed=true;
                }
                touching=down;
                heel=h;
                ball=b;
                tip=t;
            }

            public void CheckRamp(float grade,int hz,int who)
            {
                Check(time>.35f && slip<time*.28f,"apoyo en rampa de "+grade+"° a "+hz+
                      " Hz, "+slip+" m en "+time+" s",who);
            }

            public void CheckSteps(bool lateral,int hz,int who)
            {
                Check(time>.35f && slip<time*.16f,(lateral?"lateral":"escalones")+" a "+hz+
                      " Hz, "+slip+" m en "+time+" s",who);
            }

            public void Verify(float speed,int hz,int who)
            {
                string at=" a "+speed+" m/s y "+hz+" Hz";
                Check(time>.1f && slip<time*.36f,"deslizamiento durante el apoyo"+at+
                      ", "+slip+" m en "+time+" s",who);
                Check(pushed && (speed>=Stride.WalkSpeed || landed),"talón y despegue"+at,who);
            }
        }

        static float Tread(float z)
        {
            float height=0;
            for(int i=0;i<3;i++)
                if(z>=.65f+i*.54f && z<3.72f-i*.54f)height+=.15f;
            return height;
        }

        // Mismo recorrido para ambas bases. La raíz sigue la altura de la
        // huella y cada vértice se compara con el peldaño que tiene debajo.
        static void Steps(Figure model,Mesh mesh,List<Vector3> vertices,int who,int hz,bool lateral)
        {
            var root=model.root;
            var skin=root.GetComponent<SkinnedMeshRenderer>();
            var track=new GameObject("A19 · acera"){layer=8};
            var origin=new Vector3(0,200,0);
            track.transform.position=origin;
            var floor=track.AddComponent<BoxCollider>();
            floor.center=Vector3.down*.25f;
            floor.size=new Vector3(24,.5f,14);
            if(!lateral)for(int i=0;i<3;i++){
                var box=track.AddComponent<BoxCollider>();
                box.center=new Vector3(0,(i+.5f)*.15f,2.185f);
                box.size=new Vector3(4,.15f,3.07f-1.08f*i);
            }
            int layer=root.gameObject.layer;
            var old=root.position;
            try{
                root.gameObject.layer=0;
                Physics.SyncTransforms();
                var motion=new Stride();
                var left=new Support();
                var right=new Support();
                var position=origin;
                float dt=1f/hz;
                for(int j=0;j<hz*3;j++){
                    float t=j*dt;
                    var request=lateral?Vector3.right*(t<1.2f?4.1f:t<2.47f?-4.1f:0):Vector3.forward*1.5f;
                    var v=motion.Step(request,dt,true,lateral);
                    position+=v*dt;
                    if(!lateral)position.y=origin.y+Tread(position.z);
                    root.SetPositionAndRotation(position,Quaternion.identity);
                    model.Animate(dt,v.magnitude,lateral,false,v);
                    skin.BakeMesh(mesh);
                    mesh.GetVertices(vertices);
                    var space=track.transform.worldToLocalMatrix*root.localToWorldMatrix;
                    if(!lateral){
                        float low=float.MaxValue;
                        for(int k=vertices.Count-200;k<vertices.Count;k++){
                            var p=space.MultiplyPoint3x4(vertices[k]);
                            low=Mathf.Min(low,p.y-Tread(p.z));
                        }
                        Check(low>-.012f,"zapatilla dentro del escalón a "+hz+" Hz en "+j+" ("+low+" m)",who);
                        Check(low<.07f,"ambos pies en el aire al andar a "+hz+" Hz en "+j+" ("+low+" m)",who);
                    }
                    left.Sample(vertices,vertices.Count-200,space,dt,t>.2f,who,!lateral);
                    right.Sample(vertices,vertices.Count-100,space,dt,t>.2f,who,!lateral);
                }
                left.CheckSteps(lateral,hz,who);
                right.CheckSteps(lateral,hz,who);
            }finally{
                track.SetActive(false);
                Object.Destroy(track);
                root.gameObject.layer=layer;
                root.position=old;
            }
        }

        // Rampa aislada de las calles y de la partida. Se mide el movimiento
        // tangencial de la malla, no el del hueso que pivota sobre la punta.
        static void Ramp(Figure model,Mesh mesh,List<Vector3> vertices,int who,int hz,float grade)
        {
            var root=model.root;
            var skin=root.GetComponent<SkinnedMeshRenderer>();
            var plane=new GameObject("A19 · rampa"){layer=8};
            var origin=new Vector3(0,200,0);
            var tilt=Quaternion.Euler(-grade,0,0);
            plane.transform.SetPositionAndRotation(origin,tilt);
            var box=plane.AddComponent<BoxCollider>();
            box.center=Vector3.down*.25f;
            box.size=new Vector3(36,.5f,36);
            var old=root.position;
            int layer=root.gameObject.layer;
            try{
                root.gameObject.layer=0;
                Physics.SyncTransforms();
                var motion=new Stride();
                var left=new Support();
                var right=new Support();
                var position=origin;
                float dt=1f/hz;
                for(int j=0;j<hz*3;j++){
                    float t=j*dt;
                    var turn=Quaternion.Euler(0,Mathf.SmoothStep(0,90,(t-1)*1.5f),0);
                    float speed=grade==0?(t<.8f?7.6f:t<1.6f?1.5f:t<2.4f?-4.1f:0):
                                         (t<.8f?1.5f:t<2?4.1f:0);
                    var v=motion.Step(turn*Vector3.forward*speed,dt,true,false);
                    position+=v*dt;
                    position.y=origin.y+position.z*Mathf.Tan(grade*Mathf.Deg2Rad);
                    root.SetPositionAndRotation(position,turn);
                    model.Animate(dt,v.magnitude,false,false,Quaternion.Inverse(turn)*v);
                    skin.BakeMesh(mesh);
                    mesh.GetVertices(vertices);
                    var space=plane.transform.worldToLocalMatrix*root.localToWorldMatrix;
                    left.Sample(vertices,vertices.Count-200,space,dt,t>.2f,who);
                    right.Sample(vertices,vertices.Count-100,space,dt,t>.2f,who);
                }
                left.CheckRamp(grade,hz,who);
                right.CheckRamp(grade,hz,who);
            }finally{
                plane.SetActive(false);
                Object.Destroy(plane);
                root.gameObject.layer=layer;
                root.SetPositionAndRotation(old,Quaternion.identity);
            }
        }

        static void Locomotion()
        {
            foreach(int who in new[]{0,Cabinet.Maria}){
                var model=new Figure(null,who);
                var root=model.root;
                root.gameObject.layer=10;
                var skin=root.GetComponent<SkinnedMeshRenderer>();
                var bones=skin.bones;
                var mesh=new Mesh();
                var vertices=new List<Vector3>(skin.sharedMesh.vertexCount);
                Vector3 Local(int i)=>root.InverseTransformPoint(bones[i].position);
                try{
                    foreach(int hz in new[]{30,60,120}){
                        Transitions(model,bones,hz,who);
                        var motion=new Stride();
                        float dt=1f/hz;
                        Vector3 prior=Local(5);
                        void Tick(Vector3 request,bool carry=false){
                            var velocity=motion.Step(request,dt,true,carry);
                            root.position+=velocity*dt;
                            model.Animate(dt,velocity.magnitude,carry,false,root.InverseTransformDirection(velocity));
                            Check(Finite(Local(5)) && (Local(5)-prior).magnitude<dt*9,"salto de cabeza a "+hz+" Hz",who);
                            prior=Local(5);
                        }
                        foreach(float speed in new[]{1.5f,Stride.WalkSpeed,Stride.RunSpeed}){
                            float left=1,right=1,arms=0,legs=0;
                            var l=new Support();
                            var r=new Support();
                            for(int j=0;j<hz*3;j++){
                                Tick(Vector3.forward*speed);
                                skin.BakeMesh(mesh);
                                mesh.GetVertices(vertices);
                                var space=root.localToWorldMatrix;
                                l.Sample(vertices,vertices.Count-200,space,dt,j>=hz,who);
                                r.Sample(vertices,vertices.Count-100,space,dt,j>=hz,who);
                                if(j<hz)continue;
                                left=Mathf.Min(left,Local(17).y);
                                right=Mathf.Min(right,Local(21).y);
                                arms=Mathf.Max(arms,Local(9).z-Local(13).z);
                                legs=Mathf.Max(legs,Local(20).z-Local(16).z);
                            }
                            l.Verify(speed,hz,who);
                            r.Verify(speed,hz,who);
                            Check(left<.075f && right<.075f && left>-.06f && right>-.06f,
                                "apoyos bilaterales a "+speed+" m/s y "+hz+" Hz",who);
                            Check(arms>.15f && legs>.36f,"amplitud de brazos y piernas a "+speed+" m/s",who);
                        }
                        for(int j=0;j<hz;j++){
                            root.rotation=Quaternion.Euler(0,90f*(j+1)/hz,0);
                            Tick(root.forward*Stride.WalkSpeed);
                        }
                        for(int j=0;j<hz;j++)Tick(Vector3.zero);
                        Check(Mathf.Abs(Local(16).z-Local(20).z)<.18f,"frenada en reposo",who);
                        for(int j=0;j<2*hz;j++){
                            Tick(root.forward*(j<hz?4:-4),true);
                            if(j>hz/2)Check(Local(9).z>.1f && Local(13).z>.1f,"manos al invertir la marcha",who);
                        }
                        for(int j=0;j<hz;j++)Tick(Vector3.zero);
                        root.rotation=Quaternion.identity;
                    }
                    // Ensayar también la cadena de juego con suelo físico. Las
                    // pruebas de pista de arriba usan el probador sin rayos.
                    foreach(int hz in new[]{30,60,120}){
                        Ramp(model,mesh,vertices,who,hz,0);
                        Ramp(model,mesh,vertices,who,hz,12);
                        Ramp(model,mesh,vertices,who,hz,-12);
                    }
                    foreach(int hz in new[]{30,60,120}){
                        Steps(model,mesh,vertices,who,hz,true);
                        Steps(model,mesh,vertices,who,hz,false);
                    }
                }finally{Object.Destroy(mesh);Object.Destroy(root.gameObject);}
            }
        }

        [MenuItem("Trollers/Pruebas/A19 · Cambio de gabinete en Play")]
        public static void CheckInEditor()=>Debug.Log(Run());
        public static string Run()
        {
            Check(Application.isPlaying,"abre Viernes en Play Mode");
            var g=Object.FindAnyObjectByType<Friday>();
            Check(g && g.enabled,"falta la escena Viernes");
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
                    var asset=Look(model,i);
                    var other=Look(echo,i);
                    Check(asset.sharedMesh==other.sharedMesh && asset.sharedMaterial!=other.sharedMaterial,
                        "el doble comparte geometría y distingue material",i);
                    Poses(model,i,grip,scratch,samples);
                }
                Locomotion();
                return "OK A19 · 18 avatares y sus 18 dobles · 108 poses inspeccionadas · locomoción, giros, frenada, reanudación, paso lateral y escalones a 30, 60 y 120 Hz · misma partida, reloj, posición, cámara, mochila y portavasos · sin cobro.";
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
