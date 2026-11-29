using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

[Serializable]
public struct EnemyData
{
    public GameObject enemy;
    public int cost;
}
public class WaveSpawner : MonoBehaviour
{


    public int WaveGold = 100;            // cat "gold" are wave-ul
    public int CostPerUnit = 5;           // cat costa un cub
    public int GoldIncreasePerWave = 0;  // cu cat creste bugetul la fiecare wave nou
    
    //public float spawnRadius = 3f;        // Testare Wave ca cerc

    public GameObject EnemyPrefab;
    [SerializeField] int unitsPerGroup = 5;   
    public List<EnemyData> EnemyPrefabs = new();
    public List<Transform> SpawnPoints = new();

    // Numarul wave ului e acum tinut in WaveManager

    void Start()
    {
        WaveManager.Instance.WaveStarted += OnWaveStarted;
    }

    void OnDestroy()
    {
        if (WaveManager.Instance != null)
            WaveManager.Instance.WaveStarted -= OnWaveStarted;
    }

    private void OnWaveStarted(int waveNumber)
    {
        SpawnWave(waveNumber);
    }
    
    [ContextMenu("Start Next Wave")]
    private void StartNextWaveFromMenu()
    {
        if (WaveManager.Instance != null)
            WaveManager.Instance.StartNextWave();
    }

    public void SpawnWave(int waveNumber)
    {
        GameObject waveParent = new GameObject("Wave" + waveNumber);
        int gold = WaveGold + (waveNumber - 1) * GoldIncreasePerWave;
        // Pentrut testing pana la Difficulty ramping etc.
        int totalUnits = gold / CostPerUnit;
        // Debug.Log("Wave " + waveNumber + ": " + gold + " gold -> " + totalUnits + " unități");
        int groupNumber = 0;
        int remainingUnits = totalUnits;

        while (remainingUnits > 0)
        {
            int unitsInThisGroup = Mathf.Min(unitsPerGroup, remainingUnits);

            // Alegem un SpawnPoint random pentru grup
            Vector3 spawnPos = transform.position;
            if (SpawnPoints.Count > 0)
            {
                int spawnIndex = Random.Range(0, SpawnPoints.Count);
                spawnPos = SpawnPoints[spawnIndex].position;
            }

            // Alegem un prefab random din lista
            EnemyData selected = EnemyPrefabs[Random.Range(0, EnemyPrefabs.Count)];
            GameObject selectedUnit = selected.enemy;
            int unitCost = selected.cost;

            SpawnGroup(spawnPos, selectedUnit, groupNumber, unitsInThisGroup, waveParent.transform);

            remainingUnits -= unitsInThisGroup;
            groupNumber++;
        }
    }

    public void SpawnGroup(Vector3 position, GameObject unitPrefab, int groupNumber, int unitCount, Transform waveParent)
    {
        float distUnitati = 1.5f;
        float distRanduri = 1.5f;

        GameObject groupObj = new GameObject("Group" + groupNumber);
        groupObj.transform.position = position;
        groupObj.transform.SetParent(waveParent);

        int coloane = Mathf.CeilToInt(Mathf.Sqrt(unitCount));

        for (int i = 0; i < unitCount; i++)
        {
            int row = i / coloane;
            int col = i % coloane;

            int unitsInThisRow = Mathf.Min(coloane, unitCount - row * coloane);

            float rowOffsetX = (unitsInThisRow - 1) * distUnitati * 0.5f;
            float x = col * distUnitati - rowOffsetX;
            float z = row * distRanduri;

            Vector3 unitPosition = position + new Vector3(x, 0.5f, z);
            SpawnUnit(unitPrefab, unitPosition, groupObj.transform);
        }
    }

    private void SpawnUnit(GameObject unitPrefab, Vector3 position, Transform parent)
    {
        GameObject spawned = Instantiate(unitPrefab, position, Quaternion.identity, parent);
        
        HealthModule health = spawned.GetComponentInChildren<HealthModule>();
        WaveManager.Instance.RegisterEnemy(health);
    }   
    
}