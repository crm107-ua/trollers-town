using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.RenderGraphModule.Util;
using UnityEngine.Rendering.Universal;

namespace TT
{
    // El callejero y el servidor guardan el norte en -Z y el este en +X.
    // Mirando al norte, la derecha de Unity apunta al oeste. Cambiamos de
    // base al presentar la escena, antes de dibujar el HUD y después de
    // aplicar sombras, transparencias, niebla y efectos con profundidad.
    public sealed partial class Friday
    {
        sealed class OrientarIbi : ScriptableRenderPass
        {
            public Material effect;
            public OrientarIbi()
            {
                renderPassEvent=RenderPassEvent.BeforeRenderingPostProcessing;
                requiresIntermediateTexture=true;
            }
            public override void RecordRenderGraph(RenderGraph graph, ContextContainer data)
            {
                var buffers=data.Get<UniversalResourceData>();
                var src=buffers.activeColorTexture;
                var desc=graph.GetTextureDesc(src);
                desc.name="Ibi · Orientación geográfica";
                desc.clearBuffer=false;
                var dst=graph.CreateTexture(desc);
                if(effect)
                    graph.AddBlitPass(new RenderGraphUtils.BlitMaterialParameters(src,dst,new Vector2(-1,1),Vector2.right,effect,0),passName:desc.name);
                else graph.AddBlitPass(src,dst,new Vector2(-1,1),Vector2.right,passName:desc.name);
                buffers.cameraColor=dst;
            }
        }

        OrientarIbi orientacion;
        Transform escucha;
        bool VistaDeCalle=>n!=null&&mode!=ScreenMode.Roster;
        void InstalarOrientacion()
        {
            orientacion=new OrientarIbi();
            RenderPipelineManager.beginCameraRendering+=PrepararCamara;
            var listener=cam.GetComponent<AudioListener>();
            if(listener&&listener.enabled){
                listener.enabled=false;
                escucha=Studio.Group(cam.transform,"Ibi · Estéreo");
                escucha.gameObject.AddComponent<AudioListener>();
            }
        }
        void PrepararCamara(ScriptableRenderContext context,Camera eye)
        {
            if(eye==cam&&isActiveAndEnabled&&VistaDeCalle)
            {
                orientacion.effect=SymptomFilter();
                eye.GetUniversalAdditionalCameraData().scriptableRenderer.EnqueuePass(orientacion);
            }
        }
        void OrientarLetras()
        {
            // Los TextMesh tienen el origen en el centro de cada cartela.
            bool calle=VistaDeCalle;
            letters.SetFloat("_Sentido",calle?-1:1);
            letters.SetFloat("_Cull",calle?(float)CullMode.Front:(float)CullMode.Back);
            if(escucha)escucha.localRotation=calle?Quaternion.Euler(0,0,180):Quaternion.identity;
        }
        Vector3 PosicionHUD(Vector3 world)
        {
            Vector3 p=cam.WorldToViewportPoint(world);
            if(VistaDeCalle)p.x=1-p.x;
            return p;
        }
    }
}
