using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject enemyPrefab;
    public Transform[] spawnPoints;

    [Header("Debug")]
    public bool logSpawns = false;
    public bool drawGizmosAlways = true;

    // Effective non-null spawn points for the current wave
    private Transform[] effectiveSpawnPoints;

    // Persistent per-wave shuffled order and cursor
    private int[] waveOrder;
    private int waveCursor = 0;



    // Build per-wave order from valid points only
    public void PrepareWaveOrder()
    {
        effectiveSpawnPoints = GetValidSpawnPoints();
        if (effectiveSpawnPoints.Length == 0)
        {
            waveOrder = null;
            waveCursor = 0;
            return;
        }

        waveOrder = new int[effectiveSpawnPoints.Length];
        for (int i = 0; i < waveOrder.Length; i++) waveOrder[i] = i;
        ShuffleIndices(waveOrder);
        waveCursor = 0;
    }

    private Transform[] GetValidSpawnPoints()
    {
        if (spawnPoints == null || spawnPoints.Length == 0)
            return System.Array.Empty<Transform>();
        return System.Array.FindAll(spawnPoints, t => t != null);
    }

    private Transform NextSpawnPoint()
    {
        // Prefer the prepared per-wave set; fall back to current valid points
        var points = (effectiveSpawnPoints != null && effectiveSpawnPoints.Length > 0)
            ? effectiveSpawnPoints
            : GetValidSpawnPoints();

        if (points.Length == 0) return null;

        if (waveOrder == null || waveOrder.Length == 0)
            return points[Random.Range(0, points.Length)];

        if (waveCursor >= waveOrder.Length)
        {
            // All used: reshuffle for a fresh cycle
            ShuffleIndices(waveOrder);
            waveCursor = 0;
        }

        int idx = Mathf.Clamp(waveOrder[waveCursor++], 0, points.Length - 1);
        return points[idx];
    }

    private void ShuffleIndices(int[] arr)
    {
        for (int i = arr.Length - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            int tmp = arr[i];
            arr[i] = arr[j];
            arr[j] = tmp;
        }
    }

    // Spawns 'count' enemies and returns how many were spawned (with Enemy component)
    public int SpawnWave(int count)
    {
        var valid = GetValidSpawnPoints();
        if (enemyPrefab == null || valid.Length == 0 || count <= 0)
        {
            Debug.LogWarning("[EnemySpawner] Missing prefab or no valid spawn points, or invalid count.");
            return 0;
        }

        // If PrepareWaveOrder wasn't called yet, use current valid points
        if (effectiveSpawnPoints == null || effectiveSpawnPoints.Length == 0)
            effectiveSpawnPoints = valid;

        int spawned = 0;
        for (int i = 0; i < count; i++)
        {
            var point = NextSpawnPoint();
            if (point == null)
            {
                Debug.LogWarning("[EnemySpawner] No valid spawn points available.");
                break;
            }

            Vector3 spawnPos = point.position;

            // Snap to NavMesh if available; otherwise try to raycast to ground from above
            UnityEngine.AI.NavMeshHit navHit;
            if (UnityEngine.AI.NavMesh.SamplePosition(spawnPos, out navHit, 2f, UnityEngine.AI.NavMesh.AllAreas))
            {
                spawnPos = navHit.position;
            }
            else
            {
                RaycastHit rh;
                if (Physics.Raycast(spawnPos + Vector3.up * 2f, Vector3.down, out rh, 5f))
                {
                    spawnPos = rh.point;
                }
            }

            var obj = Instantiate(enemyPrefab, spawnPos, point.rotation);

            var agent = obj.GetComponent<UnityEngine.AI.NavMeshAgent>();
            if (agent != null)
            {
                agent.Warp(spawnPos);
                obj.transform.rotation = point.rotation;
            }

            if (obj.GetComponent<Enemy>() != null)
                spawned++;
            else
                Debug.LogWarning("[EnemySpawner] Spawned object has no Enemy component; it won't be tracked.");

            if (logSpawns)
            {
                Debug.Log($"[EnemySpawner] Spawned '{obj.name}' at {spawnPos} via point '{point.name}'");
            }
        }

        return spawned;
    }

    // Context menu: quick manual spawn test in Editor
    [ContextMenu("Test Spawn One")] 
    public void TestSpawnOne()
    {
        PrepareWaveOrder();
        int n = SpawnWave(1);
        Debug.Log($"[EnemySpawner] TestSpawnOne result: {n} spawned");
    }

    // Light editor-time guidance without modifying your array
    void OnValidate()
    {
        #if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            if (enemyPrefab == null)
                Debug.LogWarning("[EnemySpawner] enemyPrefab is not assigned.", this);
            if (spawnPoints == null || spawnPoints.Length == 0)
                Debug.LogWarning("[EnemySpawner] spawnPoints is empty.", this);
        }
        #endif
    }

    // Visualize spawn points in the Scene view when this spawner is selected
    void OnDrawGizmosSelected()
    {
        if (spawnPoints == null) return;
        Gizmos.color = Color.green;
        foreach (var t in spawnPoints)
        {
            if (t == null) continue;
            Gizmos.DrawSphere(t.position, 0.3f);
        }
    }

    // Optional: always draw gizmos (not just when selected)
    void OnDrawGizmos()
    {
        if (!drawGizmosAlways) return;
        if (spawnPoints == null) return;
        Gizmos.color = Color.green;
        foreach (var t in spawnPoints)
        {
            if (t == null) continue;
            Gizmos.DrawSphere(t.position, 0.25f);
        }
    }
}


