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
            if (s.statType == Stat.Cost) unitCost.text = UtilFuncs.FormatNumber(s.statValue);
            else
            {
                UnitStatBlock block = Instantiate(statBlockPrefab, statPanel);

                string statText = s.statType switch
                {
                    Stat.MaxHealth      => $"{unit.HealthModule.Health} / {s.statValue} HP",
                    Stat.Attack         => $"{s.statValue}",
                    Stat.AttackSpeed    => $"{s.statValue} / s",
                    Stat.AttackRange    => $"{s.statValue} units",
                    Stat.MoveSpeed      => $"{s.statValue} / s",
                    Stat.GoldGeneration => $"{UtilFuncs.FormatNumber(s.statValue)} / round",
                    Stat.FoodGeneration => $"{UtilFuncs.FormatNumber(s.statValue)} / round",
                    _ => ""
                };
                
                Sprite statIcon = StatIconsManager.GetIcon(s.statType); // s.statIcon ? s.statIcon : 
                
                block.Init(unit, statIcon, statText);
            }            
        }
    }
}
