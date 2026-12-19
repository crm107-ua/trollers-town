using UnityEngine;

namespace TT
{
    // One source of truth for the runtime physics and the offline server
    // export. Keep the low parapet separate from the tall central shaft.
    public static class PlazaSolids
    {
        public static void Install(Transform parent,float altitude)
        {
            void Body(string label,float x,float z,float width,float height,float depth,float yaw=0)
            {
                var t=new GameObject(label).transform;
                t.SetParent(parent,false);
                t.position=new Vector3(x,altitude+height*.5f,z);
                t.rotation=Quaternion.Euler(0,yaw,0);
                t.gameObject.AddComponent<BoxCollider>().size=new Vector3(width,height,depth);
            }
            // Five intersecting sections fit the ellipse to within a step.
            Body("La Palla · pretil",3,-18,4.44f,.79f,1.18f);
            Body("La Palla · pretil",3,-18,4.03f,.79f,1.91f);
            Body("La Palla · pretil",3,-18,3.54f,.79f,2.38f);
            Body("La Palla · pretil",3,-18,2.68f,.79f,2.91f);
            Body("La Palla · pretil",3,-18,1.51f,.79f,3.25f);
            Body("La Palla · columna",3,-18,.83f,2.04f,.83f);
            Body("Quiosc · mostrador",8.7f,-23.1f,2.94f,2.50f,2.15f,
                Mathf.Atan2(.47f,-.88f)*Mathf.Rad2Deg);
        }
    }
}
