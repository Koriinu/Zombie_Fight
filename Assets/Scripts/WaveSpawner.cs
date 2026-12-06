using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

// Spawns waves of zombies. More zombies each wave.
// Put this on an empty GameObject called "WaveSpawner".
public class WaveSpawner : MonoBehaviour
{
    enum State { Intermission, Spawning }

    [Header("References")]
    [SerializeField] GameObject zombiePrefab;
    [SerializeField] GameObject runnerPrefab;     // optional second zombie type
    [SerializeField] Transform spawnPointsRoot;   // empty object whose CHILDREN are spawn points
    [SerializeField] Transform player;            // optional: falls back to the "Player" tag

    [Header("Wave settings")]
    [SerializeField] float firstWaveDelay = 3f;
    [SerializeField] float timeBetweenWaves = 5f;
    [SerializeField] int zombiesInFirstWave = 5;
    [SerializeField] int extraZombiesPerWave = 3;
    [SerializeField] float spawnInterval = 1f;
    [SerializeField] int maxAliveAtOnce = 12;
    [SerializeField] float minSpawnDistanceFromPlayer = 12f;

    [Header("Second zombie type")]
    [SerializeField] int runnersStartAtWave = 3;
    [SerializeField, Range(0f, 1f)] float runnerChance = 0.3f;

    [Header("Events (for the HUD later)")]
    public UnityEvent<int> onWaveStarted;
    public UnityEvent<int> onWaveCleared;

    // Read these from your HUD.
    public int CurrentWave { get; private set; }
    public int ZombiesAlive { get; private set; }
    public int ZombiesLeftToSpawn { get; private set; }
    public int TotalKills { get; private set; }

    State state = State.Intermission;
    SimpleTimer intermissionTimer;
    SimpleTimer spawnTimer;
    bool stopped;

    void OnEnable()
    {
        Zombie.Died += HandleZombieDied;
    }

    void OnDisable()
    {
        Zombie.Died -= HandleZombieDied;
    }

    void Start()
    {
        if (zombiePrefab == null || spawnPointsRoot == null || spawnPointsRoot.childCount == 0)
        {
            Debug.LogError("WaveSpawner: assign Zombie Prefab and a Spawn Points Root that has child objects.", this);
            enabled = false;
            return;
        }

        if (player == null)
        {
            GameObject p = GameObject.FindWithTag("Player");
            if (p != null) player = p.transform;
        }

        intermissionTimer = new SimpleTimer(firstWaveDelay);
        spawnTimer = new SimpleTimer(spawnInterval);
    }

    void Update()
    {
        if (stopped) return;

        float dt = Time.deltaTime;

        if (state == State.Intermission)
        {
            intermissionTimer.Tick(dt);
            if (intermissionTimer.IsFinished)
            {
                StartNextWave();
            }
            return;
        }

        // State.Spawning: spawn until the wave quota is out, then wait for it to be cleared.
        spawnTimer.Tick(dt);
        if (ZombiesLeftToSpawn > 0 && ZombiesAlive < maxAliveAtOnce && spawnTimer.IsFinished)
        {
            if (SpawnZombie())
            {
                spawnTimer.Reset();
            }
        }

        if (ZombiesLeftToSpawn == 0 && ZombiesAlive == 0)
        {
            EndWave();
        }
    }

    void StartNextWave()
    {
        CurrentWave++;
        ZombiesLeftToSpawn = zombiesInFirstWave + (CurrentWave - 1) * extraZombiesPerWave;
        state = State.Spawning;
        spawnTimer.Reset();

        Debug.Log($"Wave {CurrentWave}: {ZombiesLeftToSpawn} zombies");
        onWaveStarted.Invoke(CurrentWave);
    }

    void EndWave()
    {
        state = State.Intermission;
        intermissionTimer.Duration = timeBetweenWaves;
        intermissionTimer.Reset();

        onWaveCleared.Invoke(CurrentWave);
    }

    bool SpawnZombie()
    {
        Transform point = PickSpawnPoint();

        // Snap the spawn point onto the NavMesh so the agent can start walking.
        if (!NavMesh.SamplePosition(point.position, out NavMeshHit hit, 3f, NavMesh.AllAreas))
        {
            Debug.LogWarning($"WaveSpawner: spawn point '{point.name}' is not near the NavMesh.", point);
            return false;
        }

        // Sometimes spawn the runner instead of the normal zombie.
        GameObject prefab = zombiePrefab;
        if (runnerPrefab != null && CurrentWave >= runnersStartAtWave && Random.value < runnerChance)
        {
            prefab = runnerPrefab;
        }

        GameObject go = Instantiate(prefab, hit.position, Quaternion.identity);

        NavMeshAgent agent = go.GetComponent<NavMeshAgent>();
        if (agent != null) agent.Warp(hit.position);

        Zombie zombie = go.GetComponent<Zombie>();
        if (zombie != null && player != null) zombie.SetTarget(player);

        ZombiesAlive++;
        ZombiesLeftToSpawn--;
        return true;
    }

    // Prefer spawn points that are far enough from the player.
    Transform PickSpawnPoint()
    {
        List<Transform> candidates = new List<Transform>();

        for (int i = 0; i < spawnPointsRoot.childCount; i++)
        {
            Transform child = spawnPointsRoot.GetChild(i);
            if (player == null || Vector3.Distance(child.position, player.position) >= minSpawnDistanceFromPlayer)
            {
                candidates.Add(child);
            }
        }

        if (candidates.Count == 0)
        {
            return spawnPointsRoot.GetChild(Random.Range(0, spawnPointsRoot.childCount));
        }

        return candidates[Random.Range(0, candidates.Count)];
    }

    void HandleZombieDied(Zombie z)
    {
        ZombiesAlive = Mathf.Max(0, ZombiesAlive - 1);
        TotalKills++;
    }

    // Call this from your game over logic.
    public void StopWaves()
    {
        stopped = true;
    }
}
