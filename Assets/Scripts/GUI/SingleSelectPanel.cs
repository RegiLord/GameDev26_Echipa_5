using UnityEngine;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;
using Utilities;

public class SingleSelectPanel : MonoBehaviour
{
    [Header("GUI Elements")]
    [SerializeField] private GameObject panelContent;
    [SerializeField] private Image unitIcon;
    [SerializeField] private TMP_Text unitName;
    [SerializeField] private TMP_Text unitCost;
    [SerializeField] private Transform statPanel;
    [SerializeField] private UnitStatBlock statBlockPrefab;
    [SerializeField] private List<Sprite> statIcons;
    [SerializeField] private List<string> statTexts;
    
    
        
    
    // event functions
    void Start()
    {
        SelectionManager.Instance.AfterSelection += AfterSelect;
        if (panelContent) panelContent.SetActive(false);
    }

    void OnDestroy()
    {
        SelectionManager.Instance.AfterSelection -= AfterSelect;
    }
    
    
    
    // regular functions
    private void AfterSelect(List<UnitData> selected)
    {
        foreach (Transform child in statPanel)
        {
            Destroy(child.gameObject);
        }
        
        if (selected == null || selected.Count != 1)
        {
            panelContent.SetActive(false);
            return;
        }
        
        if (panelContent) panelContent.SetActive(true);

        UnitData unit = selected[0]; 
        unitName.text = unit.UnitStats.UnitName;
        unitIcon.sprite = unit.UnitStats.UnitIcon;
        
        foreach (StatData s in unit.UnitStats.Stats)
        {
            UnitStatBlock block = Instantiate(statBlockPrefab, statPanel);

            string statText = s.StatType switch
            {
                Stat.MaxHealth   => $"{unit.HealthModule.Health} / {s.StatValue} HP",
                Stat.Attack      => $"{s.StatValue}",
                Stat.AttackSpeed => $"{s.StatValue} / s",
                Stat.AttackRange => $"{s.StatValue} units",
                Stat.MoveSpeed   => $"{s.StatValue} / s",
                _ => ""
            };
            
            block.Init(unit, s.StatIcon, statText);
        }
        // for (int i = 0; i < statIcons.Count; i++)
        // {
        //     UnitStatBlock block = Instantiate(statBlockPrefab, statPanel);
        //     block.Init(selected[0], statIcons[i], statTexts[i]);
        // }
    }
}
