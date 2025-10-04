using UnityEngine;
using System.Collections;

public class WaveManager : MonoBehaviour
{
    [Header("Wave Settings")]
    public int startCount = 3;
    public int incrementPerWave = 2;
    public float timeBetweenWaves = 3f;
    public bool autoStart = true;

    [Header("References")]
    public EnemySpawner spawner;

    public int CurrentWave { get; private set; }
    public int Alive { get; private set; }

    private bool waveInProgress = false;
    private bool advancingScheduled = false;

    void OnEnable()
    {
        Enemy.OnEnemyDied += HandleEnemyDied;
    }

    void OnDisable()
    {
        Enemy.OnEnemyDied -= HandleEnemyDied;
    }

    IEnumerator Start()
    {
        if (autoStart)
        {
            yield return new WaitForSeconds(timeBetweenWaves);
            StartNextWave();
        }
    }

    void Update()
    {
        // Fallback: if Alive is non-positive or somehow miscounted, ensure we still advance.
        if (waveInProgress && !advancingScheduled)
        {
            if (Alive <= 0)
            {
                ScheduleNextWave();
            }
        }
    }

    public void StartNextWave()
    {
        if (spawner == null)
        {
            Debug.LogWarning("[WaveManager] Spawner not assigned.");
            return;
        }

        CurrentWave++;
        int toSpawn = startCount + (CurrentWave - 1) * incrementPerWave;
        spawner.PrepareWaveOrder();
        Alive = spawner.SpawnWave(toSpawn);

        waveInProgress = true;
        advancingScheduled = false;

        Debug.Log($"[WaveManager] Wave {CurrentWave} started. Requested {toSpawn}. Alive={Alive}");

        // If nothing actually spawned (bad config), try again later so we don''t stall.
        if (Alive == 0)
        {
            ScheduleNextWave();
        }
    }

    void HandleEnemyDied(Enemy e)
    {
        Alive = Mathf.Max(Alive - 1, 0);
        if (waveInProgress && Alive == 0)
        {
            ScheduleNextWave();
        }
    }

    void ScheduleNextWave()
    {
        if (advancingScheduled) return;
        advancingScheduled = true;
        waveInProgress = false;
        Debug.Log($"[WaveManager] Wave {CurrentWave} cleared. Next in {timeBetweenWaves}s");
        StartCoroutine(BeginNextAfterDelay());
    }

    IEnumerator BeginNextAfterDelay()
    {
        yield return new WaitForSeconds(timeBetweenWaves);
        StartNextWave();
    }
}



