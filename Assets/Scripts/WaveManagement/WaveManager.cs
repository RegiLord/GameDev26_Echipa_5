using System;
using System.Collections;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance { get; private set; }

    [SerializeField] private float firstWaveDelay = 3f;      // cat asteapta pana la primul wave
    [SerializeField] private float timeBetweenWaves = 10f;   // pauza dintre wave-uri
    [SerializeField] private bool autoStartNextWave = true;  // false = wave-ul urmator porneste doar prin StartNextWave() (ex. buton)

    private int currentWave = 0;
    private bool waveActive = false;
    private int aliveEnemies = 0;
    private Coroutine pendingWave;

    public int CurrentWave => currentWave;
    public bool IsWaveActive => waveActive;
    public int AliveEnemies => aliveEnemies;

    // 
    public event Action<int> WaveStarted;
    public event Action<int> WaveEnded;

    void Awake()
    {
        Instance = this;
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    void Start()
    {
        pendingWave = StartCoroutine(StartWaveAfterDelay(firstWaveDelay));
    }

    // Public/privat 
    public void StartNextWave()
    {
        if (waveActive)
            return;

        if (pendingWave != null)
        {
            StopCoroutine(pendingWave);
            pendingWave = null;
        }

        currentWave++;
        waveActive = true;
        aliveEnemies = 0;

        //Debug.Log("Wave " + currentWave + " started");
        // Spawner-ul spawneaza in interiorul acestui apel si inregistreaza inamicii
        WaveStarted?.Invoke(currentWave);

        // Daca nu s-a inregistrat niciun inamic, terminam wave-ul ca sa nu ramana jocul blocat
        // if (aliveEnemies == 0)
        // {
        //     Debug.LogWarning("Wave " + currentWave + " nu are inamici inregistrati (lipseste HealthModule pe prefab?)");
        //     EndWave();
        // }
    }

    // Apelat de WaveSpawner pentru fiecare inamic spawnat
    public void RegisterEnemy(HealthModule enemyHealth)
    {
        if (enemyHealth == null)
        {
            Debug.LogWarning("RegisterEnemy: inamicul nu are HealthModule, nu va fi numarat.");
            return;
        }

        aliveEnemies++;

        Action handleDeath = null;
        handleDeath = () =>
        {
            enemyHealth.OnDeathEvent -= handleDeath;
            OnEnemyDied();
        };
        enemyHealth.OnDeathEvent += handleDeath;
    }

    private void OnEnemyDied()
    {
        aliveEnemies--;

        if (waveActive && aliveEnemies <= 0)
        {
            aliveEnemies = 0;
            EndWave();
        }
    }

    private void EndWave()
    {
        waveActive = false;

        //Debug.Log("Wave " + currentWave + " ended");
        WaveEnded?.Invoke(currentWave);

        if (autoStartNextWave)
            pendingWave = StartCoroutine(StartWaveAfterDelay(timeBetweenWaves));
    }

    private IEnumerator StartWaveAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        pendingWave = null;
        StartNextWave();
    }
}