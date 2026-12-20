using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor.Build;

public static class RailstarSceneBuilder
{
    static Material Mat(string name, Color color, float metallic = 0f)
    {
        var m = new Material(Shader.Find("Standard"));
        m.name = name; m.color = color; m.SetFloat("_Metallic", metallic); m.SetFloat("_Glossiness", 0.35f);
        return m;
    }

    static GameObject Cube(Transform parent, string name, Vector3 pos, Vector3 scale, Material mat)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name; go.transform.SetParent(parent); go.transform.localPosition = pos; go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = mat; return go;
    }

    static void Build()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var blue = Mat("Locomotive Blue", new Color(.035f,.16f,.42f));
        var cream = Mat("Railway Cream", new Color(.91f,.83f,.63f));
        var dark = Mat("Underframe Graphite", new Color(.07f,.08f,.09f));
        var steel = Mat("Rail Steel", new Color(.38f,.41f,.43f), .75f);
        var ballast = Mat("Track Ballast", new Color(.28f,.27f,.25f));
        var sleeper = Mat("Concrete Sleeper", new Color(.38f,.39f,.37f));
        var glass = Mat("Window Glass", new Color(.025f,.11f,.16f), .35f);
        var green = Mat("Rural Green", new Color(.17f,.34f,.13f));
        var yellow = Mat("Headlight", new Color(1f,.8f,.25f));

        var ground = Cube(null,"Ground",new Vector3(0,-.55f,45),new Vector3(90,.5f,180),green);
        var track = new GameObject("Railway Track");
        Cube(track.transform,"Ballast",new Vector3(0,-.22f,45),new Vector3(4,.25f,180),ballast);
        Cube(track.transform,"Left Rail",new Vector3(-.72f,-.04f,45),new Vector3(.12f,.18f,180),steel);
        Cube(track.transform,"Right Rail",new Vector3(.72f,-.04f,45),new Vector3(.12f,.18f,180),steel);
        for(int z=-35;z<130;z+=2) Cube(track.transform,"Sleeper",new Vector3(0,-.12f,z),new Vector3(2.4f,.16f,.28f),sleeper);

        var trainRoot = new GameObject("WAP-7 Train");
        trainRoot.transform.position = new Vector3(0,0,0);
        Cube(trainRoot.transform,"Locomotive Body",new Vector3(0,1.65f,0),new Vector3(3.05f,2.8f,15f),blue);
        Cube(trainRoot.transform,"Cream Waist Stripe",new Vector3(0,1.15f,0),new Vector3(3.08f,.32f,15.05f),cream);
        Cube(trainRoot.transform,"Front Pilot",new Vector3(0,.42f,7.45f),new Vector3(2.8f,.5f,.7f),dark);
        Cube(trainRoot.transform,"Cab Window",new Vector3(0,2.3f,7.54f),new Vector3(1.75f,.85f,.08f),glass);
        Cube(trainRoot.transform,"Headlight",new Vector3(0,2.65f,7.6f),new Vector3(.36f,.25f,.1f),yellow);

        // Original driver-cab interior: seat, instrument desk and front window framing.
        var cabDark = Mat("Cabin Charcoal", new Color(.045f,.055f,.065f));
        var display = Mat("Instrument Display", new Color(.015f,.12f,.16f), .15f);
        var seatMat = Mat("Driver Seat Fabric", new Color(.12f,.16f,.19f));
        Cube(trainRoot.transform,"Cabin Floor",new Vector3(0,.42f,5.7f),new Vector3(2.75f,.12f,3.2f),dark);
        Cube(trainRoot.transform,"Driver Console Desk",new Vector3(0,1.12f,6.55f),new Vector3(2.5f,.22f,1.15f),cabDark);
        Cube(trainRoot.transform,"Main Instrument Screen",new Vector3(0,1.42f,7.02f),new Vector3(1.05f,.48f,.09f),display);
        Cube(trainRoot.transform,"Left Instrument Screen",new Vector3(-.82f,1.38f,6.98f),new Vector3(.48f,.34f,.08f),display);
        Cube(trainRoot.transform,"Right Instrument Screen",new Vector3(.82f,1.38f,6.98f),new Vector3(.48f,.34f,.08f),display);
        Cube(trainRoot.transform,"Driver Seat Base",new Vector3(-.48f,.72f,4.55f),new Vector3(.72f,.18f,.72f),dark);
        Cube(trainRoot.transform,"Driver Seat Cushion",new Vector3(-.48f,1.0f,4.55f),new Vector3(.72f,.18f,.72f),seatMat);
        Cube(trainRoot.transform,"Driver Seat Back",new Vector3(-.48f,1.48f,4.22f),new Vector3(.72f,.9f,.18f),seatMat);
        Cube(trainRoot.transform,"Cab Side Console",new Vector3(1.13f,1.0f,5.95f),new Vector3(.32f,.72f,1.15f),cabDark);
        Cube(trainRoot.transform,"Front Windscreen Lower Frame",new Vector3(0,1.78f,7.38f),new Vector3(2.7f,.12f,.12f),dark);
        Cube(trainRoot.transform,"Front Windscreen Upper Frame",new Vector3(0,2.83f,7.38f),new Vector3(2.7f,.12f,.12f),dark);
        Cube(trainRoot.transform,"Left Windscreen Pillar",new Vector3(-1.32f,2.3f,7.38f),new Vector3(.12f,1.0f,.12f),dark);
        Cube(trainRoot.transform,"Right Windscreen Pillar",new Vector3(1.32f,2.3f,7.38f),new Vector3(.12f,1.0f,.12f),dark);
        Cube(trainRoot.transform,"Pantograph Base",new Vector3(0,3.12f,-1f),new Vector3(1.5f,.12f,2f),dark);
        Cube(trainRoot.transform,"Pantograph Arm",new Vector3(0,3.55f,-1f),new Vector3(.12f,.8f,1.7f),steel);

        for(int side=-1;side<=1;side+=2)
        {
            for(int z=-5;z<=5;z+=3)
            {
                var wheel=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                wheel.name="Driving Wheel"; wheel.transform.SetParent(trainRoot.transform);
                wheel.transform.localPosition=new Vector3(side*1.48f,.62f,z);
                wheel.transform.localRotation=Quaternion.Euler(0,0,90);
                wheel.transform.localScale=new Vector3(.95f,.18f,.95f);
                wheel.GetComponent<Renderer>().sharedMaterial=dark;
            }
        }

        for(int c=0;c<5;c++)
        {
            float z=-10.5f-c*13.5f;
            Cube(trainRoot.transform,"Passenger Coach "+(c+1),new Vector3(0,1.55f,z),new Vector3(2.9f,2.7f,12.8f),cream);
            Cube(trainRoot.transform,"Coach Roof "+(c+1),new Vector3(0,2.95f,z),new Vector3(2.75f,.18f,12.6f),blue);
            for(int w=0;w<6;w++)
                Cube(trainRoot.transform,"Coach Window",new Vector3(-1.47f,2.05f,z-5.1f+w*2.0f),new Vector3(.05f,.75f,1.05f),glass);
            for(int w=0;w<6;w++)
                Cube(trainRoot.transform,"Coach Window",new Vector3(1.47f,2.05f,z-5.1f+w*2.0f),new Vector3(.05f,.75f,1.05f),glass);
        }

        // Overhead electrification masts and contact wire
        for(int z=-20;z<130;z+=28)
        {
            Cube(null,"OHE Mast",new Vector3(-3.2f,4.2f,z),new Vector3(.16f,8.4f,.16f),steel);
            Cube(null,"OHE Cantilever",new Vector3(-1.8f,7.9f,z),new Vector3(3f,.12f,.12f),steel);
        }
        Cube(null,"Contact Wire",new Vector3(0,7.8f,50),new Vector3(.045f,.045f,160),steel);

        for(int i=0;i<18;i++)
        {
            float z=-25+i*9;
            var tree=GameObject.CreatePrimitive(PrimitiveType.Capsule);
            tree.name="Rural Tree"; tree.transform.position=new Vector3(i%2==0?7:-7,1.2f,z);
            tree.transform.localScale=new Vector3(1.3f,2.3f,1.3f); tree.GetComponent<Renderer>().sharedMaterial=green;
        }

        var light = new GameObject("Sun"); var dl=light.AddComponent<Light>(); dl.type=LightType.Directional; dl.intensity=1.15f;
        light.transform.rotation=Quaternion.Euler(48,-28,0);
        RenderSettings.ambientLight=new Color(.52f,.55f,.6f);
        var camObj=new GameObject("Main Camera"); camObj.tag="MainCamera";
        var cam=camObj.AddComponent<Camera>(); cam.fieldOfView=68;
        var follow=camObj.AddComponent<CameraFollow>(); follow.target=trainRoot.transform;
        camObj.transform.position=new Vector3(0,5.2f,-12f);

        var controller=trainRoot.AddComponent<TrainController>();
        var hud=new GameObject("Train HUD"); var hudScript=hud.AddComponent<TrainHUD>(); hudScript.train=controller;
        var cabinHud=new GameObject("Cabin Instrument Overlay");
        var cabinDashboard=cabinHud.AddComponent<TrainCabinDashboard>(); cabinDashboard.train=controller;
        var graphics=new GameObject("Graphics Quality"); graphics.AddComponent<GraphicsQualityManager>();

        PlayerSettings.defaultInterfaceOrientation=UIOrientation.LandscapeLeft;
        PlayerSettings.allowedAutorotateToLandscapeLeft=true;
        PlayerSettings.allowedAutorotateToLandscapeRight=true;
        PlayerSettings.allowedAutorotateToPortrait=false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown=false;
        PlayerSettings.Android.minSdkVersion=AndroidSdkVersions.AndroidApiLevel29;
        PlayerSettings.applicationIdentifier="com.railstar.simulator";
        PlayerSettings.runInBackground=true;
        PlayerSettings.fullScreenMode=FullScreenMode.FullScreenWindow;

        if(!AssetDatabase.IsValidFolder("Assets/Scenes")) AssetDatabase.CreateFolder("Assets","Scenes");
        EditorSceneManager.SaveScene(scene,"Assets/Scenes/RailstarDemo.unity");
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/Scenes/RailstarDemo.unity",true)};
        AssetDatabase.SaveAssets();
        Debug.Log("Railstar demo scene created. Press Play to test the first Unity 3D prototype.");
    }

    [MenuItem("Railstar/Create Demo Scene")]
    public static void CreateDemoScene() { Build(); }
}
