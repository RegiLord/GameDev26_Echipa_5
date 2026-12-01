using UnityEngine;

[RequireComponent(typeof(UnitData))]
public class Module : MonoBehaviour
{
    // Momentan nimia mai mult o clasa comuna
    protected StatsManager stats;

    protected void Awake()
    {
        var unitData = GetComponent<UnitData>();
        stats = unitData.UnitStats;
    }
    
}