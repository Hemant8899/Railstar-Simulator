using UnityEngine;

/// <summary>
/// Runtime graphics presets for a broad range of Android devices.
/// The Ultra preset is optional and may reduce frame rate or increase heat on mid-range phones.
/// </summary>
public class GraphicsQualityManager : MonoBehaviour
{
    public enum Preset { Medium, High, Ultra }
    public Preset activePreset = Preset.High;

    GUIStyle titleStyle, buttonStyle, infoStyle;
    bool showPanel = true;

    void Awake()
    {
        Apply(activePreset);
    }

    public void Apply(Preset preset)
    {
        activePreset = preset;
        QualitySettings.vSyncCount = 0;
        QualitySettings.streamingMipmapsActive = true;
        QualitySettings.streamingMipmapsMemoryBudget = 512;

        switch (preset)
        {
            case Preset.Medium:
                Application.targetFrameRate = 30;
                QualitySettings.antiAliasing = 2;
                QualitySettings.shadows = ShadowQuality.HardOnly;
                QualitySettings.shadowResolution = ShadowResolution.Low;
                QualitySettings.shadowDistance = 35f;
                QualitySettings.shadowCascades = 2;
                QualitySettings.lodBias = 1f;
                QualitySettings.maximumLODLevel = 1;
                QualitySettings.masterTextureLimit = 1;
                QualitySettings.anisotropicFiltering = AnisotropicFiltering.Enable;
                break;

            case Preset.High:
                Application.targetFrameRate = 45;
                QualitySettings.antiAliasing = 4;
                QualitySettings.shadows = ShadowQuality.All;
                QualitySettings.shadowResolution = ShadowResolution.Medium;
                QualitySettings.shadowDistance = 65f;
                QualitySettings.shadowCascades = 2;
                QualitySettings.lodBias = 1.5f;
                QualitySettings.maximumLODLevel = 0;
                QualitySettings.masterTextureLimit = 0;
                QualitySettings.anisotropicFiltering = AnisotropicFiltering.Enable;
                break;

            case Preset.Ultra:
                Application.targetFrameRate = 60;
                QualitySettings.antiAliasing = 4;
                QualitySettings.shadows = ShadowQuality.All;
                QualitySettings.shadowResolution = ShadowResolution.VeryHigh;
                QualitySettings.shadowDistance = 110f;
                QualitySettings.shadowCascades = 4;
                QualitySettings.lodBias = 2.5f;
                QualitySettings.maximumLODLevel = 0;
                QualitySettings.masterTextureLimit = 0;
                QualitySettings.anisotropicFiltering = AnisotropicFiltering.ForceEnable;
                break;
        }
    }

    void OnGUI()
    {
        float s = Mathf.Clamp(Screen.width / 900f, 0.75f, 1.35f);
        titleStyle = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(18*s), fontStyle = FontStyle.Bold, normal = { textColor = Color.white } };
        buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = Mathf.RoundToInt(15*s), fontStyle = FontStyle.Bold };
        infoStyle = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(12*s), normal = { textColor = Color.white } };

        float w = 190*s, x = Screen.width-w-16, y = 16;
        if (GUI.Button(new Rect(x,y,w,36*s), showPanel ? "GRAPHICS  ▼" : "GRAPHICS  ▲", buttonStyle))
            showPanel = !showPanel;
        if (!showPanel) return;

        GUI.Box(new Rect(x,y+40*s,w,154*s), "");
        GUI.Label(new Rect(x+10*s,y+44*s,w-20*s,25*s), "GRAPHICS QUALITY", titleStyle);
        string[] names = { "MEDIUM", "HIGH", "ULTRA HIGH" };
        for (int i=0;i<3;i++)
        {
            float by=y+(73+i*34)*s;
            if (GUI.Button(new Rect(x+9*s,by,w-18*s,29*s), names[i] + (activePreset==(Preset)i ? "  ✓" : ""), buttonStyle))
                Apply((Preset)i);
        }
        GUI.Label(new Rect(x+10*s,y+177*s,w-20*s,32*s), "Current: "+activePreset+"  |  "+Application.targetFrameRate+" FPS cap", infoStyle);
    }
}
