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
        var blue = Mat("Locomotive White Grey", new Color(.84f,.84f,.80f));
        var cream = Mat("WAP-7 Red Orange Waist Stripe", new Color(.82f,.12f,.055f));
        var dark = Mat("Underframe Graphite", new Color(.07f,.08f,.09f));
        var steel = Mat("Rail Steel", new Color(.38f,.41f,.43f), .75f);
        var ballast = Mat("Track Ballast", new Color(.28f,.27f,.25f));
        var sleeper = Mat("Concrete Sleeper", new Color(.38f,.39f,.37f));
        var glass = Mat("Window Glass", new Color(.025f,.11f,.16f), .35f);
        var green = Mat("Rural Green", new Color(.17f,.34f,.13f));
        var yellow = Mat("Headlight", new Color(1f,.8f,.25f));
        var red = Mat("Marker Red", new Color(.75f,.025f,.015f));
        var rubber = Mat("Rubber", new Color(.025f,.03f,.035f));
        var grille = Mat("Vent Grille", new Color(.12f,.14f,.16f), .45f);
        var white = Mat("Number Plate", new Color(.88f,.86f,.78f));
        var coachCream = Mat("Passenger Coach Cream", new Color(.91f,.83f,.63f));
        var coachBlue = Mat("Passenger Coach Blue Roof", new Color(.035f,.16f,.42f));
        var platformMat = Mat("Platform Concrete", new Color(.48f,.47f,.43f));
        var platformEdge = Mat("Platform Safety Yellow", new Color(.95f,.68f,.08f));
        var signalRed = Mat("Signal Red", new Color(.8f,.015f,.01f)); signalRed.EnableKeyword("_EMISSION"); signalRed.SetColor("_EmissionColor", new Color(1f,.01f,.005f)*2f);
        var signalGreen = Mat("Signal Green", new Color(.01f,.7f,.08f)); signalGreen.EnableKeyword("_EMISSION"); signalGreen.SetColor("_EmissionColor", new Color(.01f,1f,.03f)*2f);
        var stationPaint = Mat("Station Warm White", new Color(.88f,.84f,.72f));

        var ground = Cube(null,"Ground",new Vector3(0,-.55f,92),new Vector3(90,.5f,210),green);
        var track = new GameObject("Railway Track");
        Cube(track.transform,"Ballast",new Vector3(0,-.22f,92),new Vector3(4,.25f,210),ballast);
        Cube(track.transform,"Left Rail",new Vector3(-.72f,-.04f,92),new Vector3(.12f,.18f,210),steel);
        Cube(track.transform,"Right Rail",new Vector3(.72f,-.04f,92),new Vector3(.12f,.18f,210),steel);
        for(int z=-8;z<195;z+=2) Cube(track.transform,"Sleeper",new Vector3(0,-.12f,z),new Vector3(2.4f,.16f,.28f),sleeper);

        var trainRoot = new GameObject("WAP-7 Train");
        trainRoot.transform.position = new Vector3(0,0,0);
        Cube(trainRoot.transform,"Locomotive Body",new Vector3(0,1.65f,0),new Vector3(3.05f,2.8f,15f),blue);
        Cube(trainRoot.transform,"Cream Waist Stripe",new Vector3(0,1.15f,0),new Vector3(3.08f,.32f,15.05f),cream);
        Cube(trainRoot.transform,"Front Pilot",new Vector3(0,.42f,7.45f),new Vector3(2.8f,.5f,.7f),dark);
        // Shaped lower nose cheeks and cab brow.
        var noseLeft=Cube(trainRoot.transform,"Left Sloped Nose Cheek",new Vector3(-1.12f,1.42f,7.43f),new Vector3(.72f,1.35f,.24f),blue);
        noseLeft.transform.localRotation=Quaternion.Euler(0,0,-13f);
        var noseRight=Cube(trainRoot.transform,"Right Sloped Nose Cheek",new Vector3(1.12f,1.42f,7.43f),new Vector3(.72f,1.35f,.24f),blue);
        noseRight.transform.localRotation=Quaternion.Euler(0,0,13f);
        Cube(trainRoot.transform,"Lower Red Nose Band",new Vector3(0,.88f,7.58f),new Vector3(2.65f,.12f,.12f),cream);
        Cube(trainRoot.transform,"Front Cab Brow",new Vector3(0,2.98f,7.42f),new Vector3(2.65f,.18f,.24f),blue);
        // WAP-7 front face: paired windscreens, twin headlights and marker lamps.
        Cube(trainRoot.transform,"Left Front Windscreen",new Vector3(-.48f,2.28f,7.56f),new Vector3(.82f,.72f,.07f),glass);
        Cube(trainRoot.transform,"Right Front Windscreen",new Vector3(.48f,2.28f,7.56f),new Vector3(.82f,.72f,.07f),glass);
        Cube(trainRoot.transform,"Windscreen Centre Mullion",new Vector3(0,2.28f,7.61f),new Vector3(.075f,.82f,.08f),dark);
        Cube(trainRoot.transform,"Left Wiper",new Vector3(-.48f,1.98f,7.66f),new Vector3(.58f,.035f,.035f),steel);
        Cube(trainRoot.transform,"Right Wiper",new Vector3(.48f,1.98f,7.66f),new Vector3(.58f,.035f,.035f),steel);
        Cube(trainRoot.transform,"Upper Twin Headlight Housing",new Vector3(0,2.91f,7.57f),new Vector3(.72f,.28f,.16f),dark);
        Cube(trainRoot.transform,"Upper Headlight Left",new Vector3(-.19f,2.91f,7.67f),new Vector3(.19f,.17f,.05f),yellow);
        Cube(trainRoot.transform,"Upper Headlight Right",new Vector3(.19f,2.91f,7.67f),new Vector3(.19f,.17f,.05f),yellow);
        Cube(trainRoot.transform,"Left Marker Lamp",new Vector3(-1.12f,1.58f,7.58f),new Vector3(.2f,.2f,.12f),red);
        Cube(trainRoot.transform,"Right Marker Lamp",new Vector3(1.12f,1.58f,7.58f),new Vector3(.2f,.2f,.12f),red);
        Cube(trainRoot.transform,"Front Number Board",new Vector3(0,1.72f,7.59f),new Vector3(.72f,.22f,.08f),white);
        Cube(trainRoot.transform,"Front Grille",new Vector3(0,.92f,7.59f),new Vector3(1.15f,.28f,.08f),grille);
        Cube(trainRoot.transform,"Front Buffer Beam",new Vector3(0,.48f,7.72f),new Vector3(2.75f,.24f,.32f),dark);
        Cube(trainRoot.transform,"Central Coupler Shank",new Vector3(0,.38f,8.02f),new Vector3(.28f,.22f,.62f),steel);
        Cube(trainRoot.transform,"Central Coupler Head",new Vector3(0,.34f,8.34f),new Vector3(.48f,.25f,.22f),steel);
        for(int side=-1;side<=1;side+=2)
        {
            var buffer=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            buffer.name="Front Buffer"; buffer.transform.SetParent(trainRoot.transform);
            buffer.transform.localPosition=new Vector3(side*1.05f,.52f,7.88f);
            buffer.transform.localRotation=Quaternion.Euler(90,0,0);
            buffer.transform.localScale=new Vector3(.28f,.16f,.28f);
            buffer.GetComponent<Renderer>().sharedMaterial=steel;
            Cube(trainRoot.transform,"Front Grab Handle",new Vector3(side*1.32f,1.05f,7.62f),new Vector3(.045f,.48f,.045f),steel);
        }

        // Side cab glazing, access door, steps and roof-mounted air horns.
        for(int side=-1;side<=1;side+=2)
        {
            Cube(trainRoot.transform,"Cab Side Window",new Vector3(side*1.54f,2.32f,5.55f),new Vector3(.07f,.72f,1.05f),glass);
            Cube(trainRoot.transform,"Cab Door",new Vector3(side*1.54f,1.75f,4.25f),new Vector3(.07f,1.55f,1.05f),blue);
            Cube(trainRoot.transform,"Cab Door Window",new Vector3(side*1.59f,2.18f,4.25f),new Vector3(.035f,.52f,.55f),glass);
            Cube(trainRoot.transform,"Cab Door Handle",new Vector3(side*1.62f,1.72f,3.85f),new Vector3(.035f,.12f,.12f),steel);
            for(int step=0;step<3;step++)
                Cube(trainRoot.transform,"Cab Access Step",new Vector3(side*(1.48f+step*.12f),.38f-step*.12f,4.15f),new Vector3(.32f,.09f,.72f),steel);
            Cube(trainRoot.transform,"Roof Air Horn",new Vector3(side*.48f,3.12f,5.9f),new Vector3(.18f,.18f,.72f),steel);
            Cube(trainRoot.transform,"Side Red Stripe Detail",new Vector3(side*1.55f,1.15f,0f),new Vector3(.04f,.13f,14.5f),cream);
        }
        Cube(trainRoot.transform,"Roof Equipment Box",new Vector3(0,3.12f,2.6f),new Vector3(1.2f,.28f,2.0f),dark);
        Cube(trainRoot.transform,"Roof Cable Duct",new Vector3(.9f,3.1f,-3.0f),new Vector3(.12f,.14f,6.0f),steel);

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

        // Co-Co running gear: two bogies, three axles per bogie (six wheels on each side).
        for(int bogie=0;bogie<2;bogie++)
        {
            float centreZ = bogie==0 ? -3.75f : 3.75f;
            Cube(trainRoot.transform,"Bogie Frame "+(bogie+1),new Vector3(0,.62f,centreZ),new Vector3(2.72f,.34f,5.0f),dark);
            for(int axle=0;axle<3;axle++)
            {
                float z=centreZ+(axle-1)*1.72f;
                for(int side=-1;side<=1;side+=2)
                {
                    var wheel=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    wheel.name="WAP-7 Wheelset"; wheel.transform.SetParent(trainRoot.transform);
                    wheel.transform.localPosition=new Vector3(side*1.51f,.62f,z);
                    wheel.transform.localRotation=Quaternion.Euler(0,0,90);
                    wheel.transform.localScale=new Vector3(.92f,.2f,.92f);
                    wheel.GetComponent<Renderer>().sharedMaterial=steel;
                    var hub=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    hub.name="Wheel Hub"; hub.transform.SetParent(trainRoot.transform);
                    hub.transform.localPosition=new Vector3(side*1.625f,.62f,z);
                    hub.transform.localRotation=Quaternion.Euler(0,0,90);
                    hub.transform.localScale=new Vector3(.28f,.045f,.28f);
                    hub.GetComponent<Renderer>().sharedMaterial=dark;
                    Cube(trainRoot.transform,"Axle Box",new Vector3(side*1.48f,.9f,z),new Vector3(.22f,.32f,.42f),steel);
                }
            }
            for(int side=-1;side<=1;side+=2)
            {
                Cube(trainRoot.transform,"Bogie Side Frame",new Vector3(side*1.43f,.68f,centreZ),new Vector3(.16f,.42f,4.65f),steel);
                for(int spring=0;spring<4;spring++)
                    Cube(trainRoot.transform,"Suspension Detail",new Vector3(side*1.53f,1.0f,centreZ-1.65f+spring*1.1f),new Vector3(.12f,.28f,.22f),dark);
            }
        }

        // Side ventilation banks, access panels, handrails and identification plates.
        for(int side=-1;side<=1;side+=2)
        {
            for(int bank=0;bank<3;bank++)
            {
                float z=-4.5f+bank*4.5f;
                Cube(trainRoot.transform,"Side Ventilation Panel",new Vector3(side*1.535f,2.05f,z),new Vector3(.055f,.92f,2.15f),grille);
                for(int slat=0;slat<7;slat++)
                    Cube(trainRoot.transform,"Vent Slat",new Vector3(side*1.575f,1.68f+slat*.12f,z),new Vector3(.035f,.035f,1.9f),steel);
            }
            Cube(trainRoot.transform,"Side Number Plate",new Vector3(side*1.55f,2.55f,5.15f),new Vector3(.05f,.32f,1.0f),white);
            Cube(trainRoot.transform,"Side Handrail",new Vector3(side*1.57f,1.0f,6.15f),new Vector3(.04f,.8f,1.4f),yellow);
            Cube(trainRoot.transform,"Underframe Equipment",new Vector3(side*1.28f,.92f,0),new Vector3(.28f,.5f,3.0f),dark);
        }

        // Roof equipment: insulators and a raised diamond pantograph.
        for(int side=-1;side<=1;side+=2)
        {
            for(int z=-1;z<=1;z+=2)
            {
                var ins=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                ins.name="Pantograph Insulator"; ins.transform.SetParent(trainRoot.transform);
                ins.transform.localPosition=new Vector3(side*.48f,3.12f,z*.65f);
                ins.transform.localScale=new Vector3(.16f,.42f,.16f);
                ins.GetComponent<Renderer>().sharedMaterial=white;
            }
        }
        Cube(trainRoot.transform,"Pantograph Lower Crossbar",new Vector3(0,3.42f,-1f),new Vector3(1.65f,.08f,.1f),steel);
        Cube(trainRoot.transform,"Pantograph Upper Contact Bar",new Vector3(0,4.15f,-1f),new Vector3(1.45f,.07f,.1f),steel);
        for(int side=-1;side<=1;side+=2)
        {
            Cube(trainRoot.transform,"Pantograph Diagonal Arm",new Vector3(side*.38f,3.78f,-1f),new Vector3(.07f,.9f,.07f),steel);
            Cube(trainRoot.transform,"Pantograph Brace",new Vector3(side*.68f,3.78f,-1f),new Vector3(.07f,.9f,.07f),steel);
        }

        for(int c=0;c<5;c++)
        {
            float z=-10.5f-c*13.5f;
            Cube(trainRoot.transform,"Passenger Coach "+(c+1),new Vector3(0,1.55f,z),new Vector3(2.9f,2.7f,12.8f),coachCream);
            Cube(trainRoot.transform,"Coach Roof "+(c+1),new Vector3(0,2.95f,z),new Vector3(2.75f,.18f,12.6f),coachBlue);
            for(int w=0;w<6;w++)
                Cube(trainRoot.transform,"Coach Window",new Vector3(-1.47f,2.05f,z-5.1f+w*2.0f),new Vector3(.05f,.75f,1.05f),glass);
            for(int w=0;w<6;w++)
                Cube(trainRoot.transform,"Coach Window",new Vector3(1.47f,2.05f,z-5.1f+w*2.0f),new Vector3(.05f,.75f,1.05f),glass);
        }

        // Small Indian Railways-style station environment beside the demo line.
        Cube(null,"Station Platform",new Vector3(4.25f,.05f,55f),new Vector3(3.8f,.38f,48f),platformMat);
        Cube(null,"Platform Yellow Safety Line",new Vector3(2.55f,.26f,55f),new Vector3(.12f,.035f,47f),platformEdge);
        Cube(null,"Platform Edge Face",new Vector3(2.35f,-.12f,55f),new Vector3(.16f,.42f,48f),dark);
        Cube(null,"Station Building",new Vector3(8.0f,1.65f,58f),new Vector3(5.2f,3.3f,17f),stationPaint);
        Cube(null,"Station Roof",new Vector3(8.0f,3.38f,58f),new Vector3(5.8f,.28f,18f),coachBlue);
        for(int door=0;door<3;door++)
        {
            float z=52f+door*5.5f;
            Cube(null,"Station Door",new Vector3(5.35f,1.1f,z),new Vector3(.08f,2.0f,1.25f),dark);
            Cube(null,"Station Window",new Vector3(5.34f,2.0f,z+1.6f),new Vector3(.08f,.8f,1.2f),glass);
        }
        Cube(null,"Station Name Board",new Vector3(5.22f,3.0f,58f),new Vector3(.12f,.62f,7.5f),coachBlue);
        Cube(null,"Station Sign Panel",new Vector3(5.12f,3.0f,58f),new Vector3(.08f,.42f,6.8f),white);
        for(int bench=0;bench<3;bench++)
        {
            float z=43f+bench*12f;
            Cube(null,"Platform Bench Seat",new Vector3(4.2f,.72f,z),new Vector3(1.15f,.12f,.38f),dark);
            Cube(null,"Platform Bench Back",new Vector3(4.2f,1.05f,z-.16f),new Vector3(1.15f,.55f,.1f),steel);
        }
        // Two-aspect fixed signal model beside the approach.
        Cube(null,"Signal Mast",new Vector3(-3.0f,2.1f,24f),new Vector3(.12f,4.2f,.12f),dark);
        var signalHead=Cube(null,"Signal Head",new Vector3(-3.0f,4.0f,24f),new Vector3(.62f,1.25f,.42f),dark);
        var redLamp=GameObject.CreatePrimitive(PrimitiveType.Sphere);
        redLamp.name="Signal Red Aspect"; redLamp.transform.position=new Vector3(-3.0f,4.32f,24.24f);
        redLamp.transform.localScale=Vector3.one*.28f; redLamp.GetComponent<Renderer>().sharedMaterial=signalRed;
        var greenLamp=GameObject.CreatePrimitive(PrimitiveType.Sphere);
        greenLamp.name="Signal Green Aspect"; greenLamp.transform.position=new Vector3(-3.0f,3.72f,24.24f);
        greenLamp.transform.localScale=Vector3.one*.28f; greenLamp.GetComponent<Renderer>().sharedMaterial=signalGreen;
        var signalControl=signalHead.AddComponent<RailwaySignalController>();
        signalControl.redAspect=redLamp.GetComponent<Renderer>();
        signalControl.greenAspect=greenLamp.GetComponent<Renderer>();
        signalControl.isGreen=true;
        Cube(null,"Signal Base",new Vector3(-3.0f,.12f,24f),new Vector3(.65f,.24f,.65f),steel);
        for(int lamp=0;lamp<5;lamp++)
        {
            float z=34f+lamp*9f;
            Cube(null,"Platform Lamp Post",new Vector3(5.7f,2.2f,z),new Vector3(.12f,4.4f,.12f),steel);
            Cube(null,"Platform Lamp Arm",new Vector3(5.45f,4.3f,z),new Vector3(.65f,.1f,.1f),steel);
            var glow=GameObject.CreatePrimitive(PrimitiveType.Sphere);
            glow.name="Platform Lamp"; glow.transform.position=new Vector3(5.1f,4.18f,z);
            glow.transform.localScale=Vector3.one*.22f; glow.GetComponent<Renderer>().sharedMaterial=yellow;
        }

        // Road overbridge crossing above the railway line.
        var bridgeMat=Mat("Road Overbridge Concrete",new Color(.42f,.43f,.44f));
        Cube(null,"Road Overbridge Deck",new Vector3(0,7.1f,96f),new Vector3(13f,.55f,4.5f),bridgeMat);
        Cube(null,"Bridge Left Parapet",new Vector3(-6.2f,7.75f,96f),new Vector3(.35f,.8f,4.5f),bridgeMat);
        Cube(null,"Bridge Right Parapet",new Vector3(6.2f,7.75f,96f),new Vector3(.35f,.8f,4.5f),bridgeMat);
        for(int side=-1;side<=1;side+=2)
            Cube(null,"Bridge Pier",new Vector3(side*5.7f,3.45f,96f),new Vector3(.85f,6.9f,.9f),bridgeMat);

        // Overhead electrification masts and contact wire
        for(int z=-8;z<195;z+=28)
        {
            Cube(null,"OHE Mast",new Vector3(-3.2f,4.2f,z),new Vector3(.16f,8.4f,.16f),steel);
            Cube(null,"OHE Cantilever",new Vector3(-1.8f,7.9f,z),new Vector3(3f,.12f,.12f),steel);
        }
        Cube(null,"Contact Wire",new Vector3(0,7.8f,94),new Vector3(.045f,.045f,210),steel);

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
        var route=new GameObject("Real Mumbai New Delhi Route"); route.AddComponent<RealRouteBuilder>();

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
