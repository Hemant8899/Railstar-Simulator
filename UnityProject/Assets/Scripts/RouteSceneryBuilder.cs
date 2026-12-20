using UnityEngine;

public class RouteSceneryBuilder : MonoBehaviour
{
    public float routeEndZ = 181f;
    public float spacing = 9f;

    void Start()
    {
        var field = Mat("Route Field", new Color(.25f,.39f,.17f));
        var treeMat = Mat("Route Tree", new Color(.12f,.29f,.10f));
        var trunkMat = Mat("Tree Trunk", new Color(.25f,.16f,.09f));
        var houseMat = Mat("Village Plaster", new Color(.78f,.68f,.49f));
        var roofMat = Mat("Village Roof", new Color(.32f,.12f,.08f));
        var waterMat = Mat("River Water", new Color(.10f,.30f,.43f));
        var bridgeMat = Mat("River Bridge", new Color(.38f,.40f,.42f));

        Create("West Field", new Vector3(-15f,-.43f,routeEndZ*.5f), new Vector3(24f,.12f,routeEndZ+15f), field);
        Create("East Field", new Vector3(15f,-.43f,routeEndZ*.5f), new Vector3(24f,.12f,routeEndZ+15f), field);

        // Rural tree lines on both sides of the compressed route.
        for (float z=8f; z<routeEndZ; z+=spacing)
        {
            float offset = Mathf.Sin(z*.31f)*2.5f;
            AddTree(-8.5f+offset,z,treeMat,trunkMat,1f+(z%3f)*.08f);
            AddTree(8.5f-offset,z+3f,treeMat,trunkMat,1.15f);
        }

        // Small villages placed between major timetable stops.
        float[] villageZ = { 18f, 48f, 76f, 111f, 151f, 169f };
        for (int i=0;i<villageZ.Length;i++)
        {
            float z=villageZ[i];
            for(int house=0;house<3;house++)
            {
                float x=house==0?-12f:(house==1?12f:-15f);
                float hz=z+(house==2?5f:0f);
                Create("Route Village House",new Vector3(x,1f,hz),new Vector3(3f,2f,3.2f),houseMat);
                Create("Village Roof",new Vector3(x,2.15f,hz),new Vector3(3.3f,.35f,3.5f),roofMat);
            }
        }

        // A short river crossing and embankments, away from station platforms.
        Create("River",new Vector3(0,-.28f,126f),new Vector3(34f,.08f,7f),waterMat);
        Create("River Bridge Deck",new Vector3(0,.12f,126f),new Vector3(5f,.42f,8f),bridgeMat);
        for(int side=-1;side<=1;side+=2)
        {
            Create("River Bridge Pier",new Vector3(side*2.1f,-.25f,126f),new Vector3(.55f,.8f,1.1f),bridgeMat);
            Create("Bridge Guard Rail",new Vector3(side*2.45f,.65f,126f),new Vector3(.12f,.7f,8f),bridgeMat);
        }
    }

    void AddTree(float x,float z,Material leaves,Material trunk,float scale)
    {
        var stem=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        stem.name="Route Tree Trunk";
        stem.transform.position=new Vector3(x,.45f*scale,z);
        stem.transform.localScale=new Vector3(.22f*scale,.55f*scale,.22f*scale);
        stem.GetComponent<Renderer>().sharedMaterial=trunk;

        var crown=GameObject.CreatePrimitive(PrimitiveType.Sphere);
        crown.name="Route Tree Crown";
        crown.transform.position=new Vector3(x,1.55f*scale,z);
        crown.transform.localScale=new Vector3(1.8f*scale,2.2f*scale,1.8f*scale);
        crown.GetComponent<Renderer>().sharedMaterial=leaves;
    }

    static Material Mat(string name,Color color)
    {
        var material=new Material(Shader.Find("Standard"));
        material.name=name;
        material.color=color;
        return material;
    }

    static void Create(string name,Vector3 position,Vector3 scale,Material material)
    {
        var go=GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name=name;
        go.transform.position=position;
        go.transform.localScale=scale;
        go.GetComponent<Renderer>().sharedMaterial=material;
    }
}