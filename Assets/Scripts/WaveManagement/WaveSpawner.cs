using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

[Serializable]
public struct EnemyData
{
    public GameObject enemy;
    public int cost;
    public int UnlockWave;
    public float BaseWeight;
    public float WeightPerWave;
    //de discutat: buffuri per wave?
    //TO DO: De testat valori
}
public class WaveSpawner : MonoBehaviour
{


    public int WaveGold = 100;            // cat "gold" are wave-ul
    //public int CostPerUnit = 5;           // cat costa un cub
    public int GoldIncreasePerWave = 20;  // cu cat creste bugetul la fiecare wave nou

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
        // Debug.Log("Wave " + waveNumber + ": " + gold + " gold -> " + totalUnits + " unități");
        int groupNumber = 0;

        while (true)
        {
            int unitIndex = PickUnitIndex(waveNumber, gold);
            if (unitIndex == -1)
                break;

            EnemyData selected = EnemyPrefabs[unitIndex];
            GameObject selectedUnit = selected.enemy;
            int unitCost = selected.cost;

            // Grupul e cat de mare ne permitem, dar maximu e unitsPerGroup
            int unitsInThisGroup = Mathf.Min(unitsPerGroup, gold / unitCost);

            //SpawnPoint random (grup)
            Vector3 spawnPos = transform.position;
            if (SpawnPoints.Count > 0)
            {
                int spawnIndex = Random.Range(0, SpawnPoints.Count);
                spawnPos = SpawnPoints[spawnIndex].position;
            }

            SpawnGroup(spawnPos, selectedUnit, groupNumber, unitsInThisGroup, waveParent.transform);

            gold -= unitsInThisGroup * unitCost;
            groupNumber++;
        }
    }

    private int PickUnitIndex(int waveNumber, int gold)
    {
        float totalWeight = 0f;
        for (int i = 0; i < EnemyPrefabs.Count; i++)
        {
            if (CanSpawn(EnemyPrefabs[i], waveNumber, gold))
                totalWeight += GetWeight(EnemyPrefabs[i], waveNumber);
        }

        if (totalWeight <= 0f)
            return -1;

        // Alegem random unitatea ( bazat pe weighturi)
        float roll = Random.Range(0f, totalWeight);
        float limit = 0f;
        int lastIndex = -1;
        for (int i = 0; i < EnemyPrefabs.Count; i++)
        {
            if (!CanSpawn(EnemyPrefabs[i], waveNumber, gold))
                continue;

            limit += GetWeight(EnemyPrefabs[i], waveNumber);
            if (roll < limit)
                return i;

            lastIndex = i;
        }
        return lastIndex;
    }

    private bool CanSpawn(EnemyData data, int waveNumber, int gold)
    {
        if (data.enemy == null)
            return false;

        // cost 0 ar bloca bucla din SpawnWave
        if (data.cost <= 0)
            return false;

        if (data.cost > gold)
            return false;

        if (GetWeight(data, waveNumber) <= 0f)
            return false;

        return true;
    }

    private float GetWeight(EnemyData data, int waveNumber)
    {
        int unlockWave = Mathf.Max(1, data.UnlockWave);
        if (waveNumber < unlockWave)
            return 0f;

        return Mathf.Max(0f, data.BaseWeight + data.WeightPerWave * (waveNumber - unlockWave));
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