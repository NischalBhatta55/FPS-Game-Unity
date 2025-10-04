using TMPro;
using UnityEngine;

public class WaveHUDTMP : MonoBehaviour
{
    [Header("References")]
    public WaveManager waveManager;
    public TextMeshProUGUI label;
    public bool autoFind = true;

    [Header("Format")]
    public string format = "Wave {0} — Enemies Alive: {1}";

    void Awake()
    {
        if (autoFind)
        {
            if (waveManager == null) waveManager = FindObjectOfType<WaveManager>();
            if (label == null) label = GetComponent<TextMeshProUGUI>();
        }
    }

    void Update()
    {
        if (label == null || waveManager == null) return;
        label.text = string.Format(format, waveManager.CurrentWave, waveManager.Alive);
    }
}

