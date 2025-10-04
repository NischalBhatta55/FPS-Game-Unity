using UnityEngine;

public class WaveHUD : MonoBehaviour
{
    [Header("References")]
    public WaveManager waveManager;
    public bool autoFindWaveManager = true;

    [Header("Display")]    
    public int fontSize = 18;
    public Vector2 screenOffset = new Vector2(12, 12);

    void Awake()
    {
        if (autoFindWaveManager && waveManager == null)
        {
            waveManager = FindObjectOfType<WaveManager>();
        }
    }

    void OnGUI()
    {
        if (waveManager == null) return;

        string text = $"Wave {waveManager.CurrentWave} — Enemies Alive: {waveManager.Alive}";

        var style = new GUIStyle(GUI.skin.label)
        {
            fontSize = fontSize,
            normal = { textColor = Color.white }
        };

        // Simple drop shadow for readability
        Rect r = new Rect(screenOffset.x, screenOffset.y, Screen.width, 30);
        var shadow = new GUIStyle(style);
        shadow.normal.textColor = new Color(0, 0, 0, 0.6f);
        GUI.Label(new Rect(r.x + 1, r.y + 1, r.width, r.height), text, shadow);
        GUI.Label(r, text, style);
    }
}

