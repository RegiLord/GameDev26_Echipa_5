using System;
using System.Collections.Generic;
using UnityEditor.Callbacks;
using UnityEngine;
using Utilities;

[Serializable]
public struct StatIconData
{
    public Stat statType;
    public Sprite statIcon;
}

[CreateAssetMenu(fileName = "StatIconsManager", menuName = "Scriptable Objects/StatIconsManager")]
public class StatIconsManager : ScriptableObject
{
    private static StatIconsManager _instance;
    private static StatIconsManager Instance
    {
        get
        {
            if (!_instance)
            {
                _instance = Resources.Load<StatIconsManager>("GlobalObjects/StatIconsManager");
                if (!_instance)
                {
                    Debug.LogError("StatIconsManager asset not found!!!");
                }
            }
            return _instance;
        }
    }

    [SerializeField] private List<StatIconData> statIcons = new List<StatIconData>();
    private static Dictionary<Stat, Sprite> _iconDict = new Dictionary<Stat, Sprite>();

    private void OnEnable() => BuildDictionary();
    private void OnValidate() => BuildDictionary();

    private void BuildDictionary()
    {
        _iconDict.Clear();
        foreach (var entry in statIcons)
        {
            if (!_iconDict.ContainsKey(entry.statType))
            {
                _iconDict.Add(entry.statType, entry.statIcon);
            }
        }
    }

    public static Sprite GetIcon(Stat stat)
    {
        if (!Instance) return null;
        return _iconDict.GetValueOrDefault(stat, null);
    }

    // public static Sprite GetIcon(StatData statData)
    // {
    //     if (statData.StatIcon != null)
    //         return statData.StatIcon;
    //
    //     return GetIcon(statData.StatType);
    // }
}