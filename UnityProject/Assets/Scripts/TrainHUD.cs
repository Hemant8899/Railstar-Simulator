using UnityEngine;

public class TrainHUD : MonoBehaviour
{
    public TrainController train;
    GUIStyle panel, speedStyle, buttonStyle, labelStyle;

    void OnGUI()
    {
        if (train == null) return;
        float scale = Mathf.Clamp(Screen.width / 900f, 0.75f, 1.5f);
        panel = new GUIStyle(GUI.skin.box) { fontSize = Mathf.RoundToInt(18 * scale), alignment = TextAnchor.MiddleLeft };
        speedStyle = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(34 * scale), fontStyle = FontStyle.Bold, normal = { textColor = Color.white } };
        buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = Mathf.RoundToInt(18 * scale), fontStyle = FontStyle.Bold };
        labelStyle = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(16 * scale), normal = { textColor = Color.white } };

        GUI.Box(new Rect(16, 16, 220 * scale, 112 * scale), "");
        GUI.Label(new Rect(28, 20, 190 * scale, 48 * scale), train.speedKmh.ToString("000") + " km/h", speedStyle);
        GUI.Label(new Rect(28, 72, 190 * scale, 28 * scale), "WAP-7  |  " + (train.throttle > 0 ? "POWER" : train.brake > 0 ? "BRAKING" : "COAST"), labelStyle);

        float bw = 110 * scale, bh = 58 * scale, y = Screen.height - bh - 22;
        if (GUI.RepeatButton(new Rect(Screen.width - bw * 2 - 32, y, bw, bh), "POWER +", buttonStyle)) train.SetThrottle(1);
        else train.SetThrottle(0);
        if (GUI.RepeatButton(new Rect(Screen.width - bw - 18, y, bw, bh), "BRAKE", buttonStyle)) train.SetBrake(1);
        else train.SetBrake(0);

        if (GUI.Button(new Rect(18, Screen.height - 76 * scale, 92 * scale, 54 * scale), "VIEW", buttonStyle))
        {
            CameraFollow rig = FindFirstObjectByType<CameraFollow>();
            if (rig != null) rig.ToggleView();
        }
        if (GUI.Button(new Rect(120 * scale, Screen.height - 76 * scale, 92 * scale, 54 * scale), "HORN", buttonStyle))
            train.ToggleHorn();
        GUI.Label(new Rect(18, 140 * scale, 300 * scale, 30 * scale), "W / ↑  Power     S / ↓  Brake     C  Camera", labelStyle);
    }
}
