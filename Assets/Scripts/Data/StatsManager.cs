using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Utilities;

[Serializable]
public struct StatData
{
    public Stat StatType;
    public float StatValue;
}

[CreateAssetMenu(fileName = "StatsManager", menuName = "Scriptable Objects/StatsManager")]
public class StatsManager : ScriptableObject
{
    [SerializeField] private string name = "";
    public List<StatData> Stats = new List<StatData>();

    private Dictionary<Stat, float> statDict = new Dictionary<Stat, float>();

    void OnEnable()
    {
        buildDictionary();
    }
    
    void OnValidate()
    {
        buildDictionary();
    }

    private void buildDictionary()
    {
        statDict.Clear();
        foreach (var stat in Stats)
        {
            if (!statDict.ContainsKey(stat.StatType))
            {
                statDict.Add(stat.StatType, stat.StatValue);
            }
        }
    }
    
    public float GetStat(string statName)
    {
        return GetStat(Enum.Parse<Stat>(statName));
    }
    public float GetStat(Stat stat)
    {
        if (statDict.ContainsKey(stat))
            return statDict[stat];
        return 0f;
    }

}
