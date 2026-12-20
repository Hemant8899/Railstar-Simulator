using UnityEngine;

// Independent in-cab instrument overlay for Railstar Simulator.
public class TrainCabinDashboard : MonoBehaviour
{
    public TrainController train;
    GUIStyle heading, value, label;
    Texture2D panelTexture;

    void OnGUI()
    {
        var rig = FindFirstObjectByType<CameraFollow>();
        if (rig == null || !rig.cabinView || train == null) return;

        float s = Mathf.Clamp(Screen.width / 1000f, .75f, 1.3f);
        heading = new GUIStyle(GUI.skin.label) { fontSize=Mathf.RoundToInt(13*s), fontStyle=FontStyle.Bold, normal={textColor=new Color(.45f,.85f,1f)} };
        value = new GUIStyle(GUI.skin.label) { fontSize=Mathf.RoundToInt(24*s), fontStyle=FontStyle.Bold, alignment=TextAnchor.MiddleCenter, normal={textColor=Color.white} };
        label = new GUIStyle(GUI.skin.label) { fontSize=Mathf.RoundToInt(11*s), alignment=TextAnchor.MiddleCenter, normal={textColor=new Color(.78f,.86f,.9f)} };

        float w=Screen.width, h=Screen.height;
        Panel(new Rect(w*.34f,h-112*s,w*.32f,94*s));
        GUI.Label(new Rect(w*.35f,h-105*s,w*.30f,22*s),"RAILSTAR  •  LOCOMOTIVE CONTROL",heading);
        GUI.Label(new Rect(w*.35f,h-80*s,w*.095f,35*s),train.speedKmh.ToString("000"),value);
        GUI.Label(new Rect(w*.45f,h-76*s,w*.07f,28*s),"KM/H",heading);
        GUI.Label(new Rect(w*.53f,h-80*s,w*.11f,35*s),Mathf.RoundToInt(train.throttle*100)+"%",value);
        GUI.Label(new Rect(w*.53f,h-52*s,w*.11f,18*s),"TRACTION",label);
        GUI.Label(new Rect(w*.65f,h-80*s,w*.09f,35*s),Mathf.RoundToInt(train.brake*100)+"%",value);
        GUI.Label(new Rect(w*.65f,h-52*s,w*.09f,18*s),"BRAKE",label);

        Panel(new Rect(14*s,h-92*s,160*s,74*s));
        GUI.Label(new Rect(22*s,h-86*s,145*s,20*s),"CAB STATUS",heading);
        GUI.Label(new Rect(22*s,h-62*s,145*s,18*s),train.headlightOn?"HEADLIGHT  ON":"HEADLIGHT  OFF",label);
        GUI.Label(new Rect(22*s,h-43*s,145*s,18*s),train.doorsOpen?"DOORS  OPEN":"DOORS  LOCKED",label);

        Panel(new Rect(w-174*s,h-92*s,160*s,74*s));
        GUI.Label(new Rect(w-166*s,h-86*s,145*s,20*s),"AUXILIARY",heading);
        GUI.Label(new Rect(w-166*s,h-62*s,145*s,18*s),train.wipersOn?"WIPER  ACTIVE":"WIPER  PARKED",label);
        GUI.Label(new Rect(w-166*s,h-43*s,145*s,18*s),train.hornActive?"HORN  ACTIVE":"HORN  READY",label);

        GUI.Label(new Rect(w*.37f,18*s,w*.26f,22*s),"CAB VIEW  /  FORWARD TRACK CAMERA",heading);
    }

    void Panel(Rect r)
    {
        Color old=GUI.color; GUI.color=new Color(.015f,.045f,.065f,.88f);
        GUI.Box(r,GUIContent.none); GUI.color=old;
    }
}