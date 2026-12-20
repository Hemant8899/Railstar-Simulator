using UnityEngine;

// Original Railstar driver-console HUD. Designed independently for this project.
public class TrainHUD : MonoBehaviour
{
    public TrainController train;
    GUIStyle panel, title, metric, small, button, activeButton;
    float power;
    float brake;
    bool showSystems = true;

    void OnGUI()
    {
        if (train == null) return;
        float s = Mathf.Clamp(Screen.width / 1100f, 0.72f, 1.35f);
        float margin = 18f * s;
        panel = new GUIStyle(GUI.skin.box);
        panel.normal.background = Texture2D.whiteTexture;
        panel.normal.textColor = Color.white;
        panel.fontSize = Mathf.RoundToInt(14 * s);
        title = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(15*s), fontStyle = FontStyle.Bold, normal = { textColor = new Color(.55f,.85f,1f) } };
        metric = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(30*s), fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft, normal = { textColor = Color.white } };
        small = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(12*s), normal = { textColor = new Color(.8f,.86f,.9f) } };
        button = new GUIStyle(GUI.skin.button) { fontSize = Mathf.RoundToInt(13*s), fontStyle = FontStyle.Bold };
        activeButton = new GUIStyle(button);
        activeButton.normal.textColor = new Color(.3f,1f,.65f);

        // Top-left: compact train identity and route telemetry.
        Rect info = new Rect(margin, margin, 270*s, 140*s);
        DrawPanel(info);
        GUI.Label(new Rect(info.x+14*s,info.y+8*s,210*s,22*s),"RAILSTAR  /  DRIVER DESK",title);
        GUI.Label(new Rect(info.x+14*s,info.y+34*s,210*s,42*s),train.speedKmh.ToString("000"),metric);
        GUI.Label(new Rect(info.x+118*s,info.y+49*s,100*s,22*s),"KM/H",title);
        GUI.Label(new Rect(info.x+14*s,info.y+83*s,240*s,22*s),"WAP-7  •  MAIN LINE SERVICE",small);\n        var route=FindFirstObjectByType<RealRouteBuilder>();\n        if(route!=null) { var next=route.GetNextStation(train.transform.position.z); GUI.Label(new Rect(info.x+14*s,info.y+108*s,245*s,22*s),"NEXT  "+next.code+"  /  "+route.GetDistanceToNext(train.transform.position.z).ToString("0")+" KM",small); }

        // Top-right: independent system status.
        Rect sys = new Rect(Screen.width-220*s-margin,margin,220*s,116*s);
        DrawPanel(sys);
        GUI.Label(new Rect(sys.x+12*s,sys.y+8*s,195*s,20*s),"LOCOMOTIVE SYSTEMS",title);
        GUI.Label(new Rect(sys.x+12*s,sys.y+34*s,195*s,20*s),"POWER   "+Mathf.RoundToInt(train.throttle*100)+"%",small);
        GUI.Label(new Rect(sys.x+12*s,sys.y+57*s,195*s,20*s),"BRAKE   "+Mathf.RoundToInt(train.brake*100)+"%",small);
        GUI.Label(new Rect(sys.x+12*s,sys.y+80*s,195*s,20*s),train.brake>0?"BRAKE APPLIED":train.throttle>0?"TRACTION ACTIVE":"COASTING",title);

        // Bottom driver controls: vertical-style power/brake sliders and tactile switches.
        float bottom = Screen.height-150*s;
        Rect controls = new Rect(margin,bottom,Screen.width-2*margin,132*s);
        DrawPanel(controls);
        GUI.Label(new Rect(controls.x+14*s,controls.y+7*s,130*s,20*s),"TRACTION",title);
        GUI.Label(new Rect(controls.x+14*s,controls.y+37*s,42*s,24*s),Mathf.RoundToInt(power*100)+"%",small);
        power = GUI.HorizontalSlider(new Rect(controls.x+62*s,controls.y+43*s,150*s,22*s),power,0,1);
        train.SetThrottle(power);
        GUI.Label(new Rect(controls.x+14*s,controls.y+72*s,130*s,20*s),"BRAKE",title);
        GUI.Label(new Rect(controls.x+14*s,controls.y+100*s,42*s,20*s),Mathf.RoundToInt(brake*100)+"%",small);
        brake = GUI.HorizontalSlider(new Rect(controls.x+62*s,controls.y+106*s,150*s,22*s),brake,0,1);
        train.SetBrake(brake);

        float bx=controls.x+235*s, by=controls.y+26*s, bw=76*s, bh= seventy(s);
        SystemButton(new Rect(bx,by,bw,bh),"HORN",train.hornActive,()=>train.ToggleHorn());
        SystemButton(new Rect(bx+82*s,by,bw,bh),"LIGHT",train.headlightOn,()=>train.ToggleHeadlight());
        SystemButton(new Rect(bx+164*s,by,bw,bh),"WIPER",train.wipersOn,()=>train.ToggleWipers());
        SystemButton(new Rect(bx+246*s,by,bw,bh),"DOORS",train.doorsOpen,()=>train.ToggleDoors());
        SystemButton(new Rect(bx+328*s,by,bw,bh),"CAMERA",false,()=>{ var c=FindFirstObjectByType<CameraFollow>(); if(c!=null)c.ToggleView(); });
        SystemButton(new Rect(bx+410*s,by,bw,bh),"SIGNAL",false,()=>train.ToggleSignal());
        GUI.Label(new Rect(bx,by+bh+8*s,430*s,18*s),"Touch controls  •  Keyboard: W/↑ Power   S/↓ Brake   C Camera   H Horn",small);
    }

    float seventy(float scale) { return 54f*scale; }
    void DrawPanel(Rect r)
    {
        Color old=GUI.color; GUI.color=new Color(.035f,.075f,.11f,.94f);
        GUI.Box(r,GUIContent.none,GUI.skin.box); GUI.color=old;
    }
    void SystemButton(Rect r,string text,bool active,System.Action action)
    {
        if(GUI.Button(r,text,active?activeButton:button)) action();
    }
}