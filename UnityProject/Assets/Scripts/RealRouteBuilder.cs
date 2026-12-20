using UnityEngine;

[System.Serializable]
public class RouteStation
{
    public string code;
    public string stationName;
    public float distanceKm;
    public int day;
    public string arrival;
    public string departure;
}

public class RealRouteBuilder : MonoBehaviour
{
    // 1 Unity unit represents 7.7 km. The full 1,385.6 km route is
    // compressed to approximately 180 Unity units for the playable scene.
    public float unitsPerKm = 0.13f;
    public float TotalDistanceKm => stations[stations.Length - 1].distanceKm;
    public RouteStation[] stations =
    {
        new RouteStation { code="MMCT", stationName="MUMBAI CENTRAL", distanceKm=0f, day=1, departure="17:00" },
        new RouteStation { code="BVI", stationName="BORIVALI", distanceKm=29.5f, day=1, arrival="17:20", departure="17:22" },
        new RouteStation { code="ST", stationName="SURAT", distanceKm=263f, day=1, arrival="19:43", departure="19:48" },
        new RouteStation { code="BRC", stationName="VADODARA JN", distanceKm=392.8f, day=1, arrival="21:06", departure="21:16" },
        new RouteStation { code="RTM", stationName="RATLAM JN", distanceKm=653.6f, day=2, arrival="00:25", departure="00:28" },
        new RouteStation { code="NAD", stationName="NAGDA JN", distanceKm=694.7f, day=2, arrival="01:08", departure="01:10" },
        new RouteStation { code="KOTA", stationName="KOTA JN", distanceKm=920.1f, day=2, arrival="03:15", departure="03:20" },
        new RouteStation { code="NDLS", stationName="NEW DELHI", distanceKm=1385.6f, day=2, arrival="08:32" }
    };

    void Start()
    {
        var platformMat = MakeMaterial("Route Platform", new Color(.48f,.47f,.43f));
        var yellowMat = MakeMaterial("Route Safety Line", new Color(.95f,.68f,.08f));
        var signMat = MakeMaterial("Route Station Sign", new Color(.03f,.14f,.36f));
        var textMat = MakeMaterial("Route Sign Text", Color.white);
        var buildingMat = MakeMaterial("Route Station Building", new Color(.83f,.79f,.68f));

        foreach (var station in stations)
        {
            float z = station.distanceKm * unitsPerKm;
            CreateCube("Platform - " + station.code, new Vector3(4.25f,.05f,z),
                new Vector3(3.8f,.38f,22f), platformMat);
            CreateCube("Yellow Line - " + station.code, new Vector3(2.55f,.26f,z),
                new Vector3(.12f,.035f,21.5f), yellowMat);
            CreateCube("Station Building - " + station.code, new Vector3(8f,1.55f,z+5f),
                new Vector3(5.2f,3.1f,12f), buildingMat);
            CreateCube("Station Roof - " + station.code, new Vector3(8f,3.18f,z+5f),
                new Vector3(5.8f,.25f,12.5f), signMat);

            var board = CreateCube("Station Nameboard - " + station.code,
                new Vector3(5.2f,3.5f,z-7f), new Vector3(.15f,.8f,9f), signMat);
            var label = new GameObject("Station Text - " + station.code);
            label.transform.position = new Vector3(5.08f,3.48f,z-7f);
            label.transform.rotation = Quaternion.Euler(0,90,0);
            var text = label.AddComponent<TextMesh>();
            text.text = station.stationName + "\\n" + station.code + "  •  " + station.distanceKm.ToString("0") + " KM";
            text.characterSize = .22f;
            text.fontSize = 48;
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.color = Color.white;
            text.GetComponent<MeshRenderer>().sharedMaterial = textMat;
        }
    }

    static Material MakeMaterial(string name, Color color)
    {
        var material = new Material(Shader.Find("Standard"));
        material.name = name;
        material.color = color;
        return material;
    }

    static GameObject CreateCube(string name, Vector3 position, Vector3 scale, Material material)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.position = position;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = material;
        return go;
    }
}