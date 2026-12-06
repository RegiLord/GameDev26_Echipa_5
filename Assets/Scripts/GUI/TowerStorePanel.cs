using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TowerStorePanel : MonoBehaviour
{
    [Header("GUI Elements")]
    [SerializeField] private GameObject panelContent;
    [SerializeField] private TMP_Text headerText;
    [SerializeField] private Transform gridContainer;
    [SerializeField] private TowerPortrait iconPrefab;

    
    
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
        foreach (Transform child in gridContainer)
        {
            Destroy(child.gameObject);
        }

        if (selected == null || selected.Count <= 1)
        {
            panelContent.SetActive(false);
            return;
        }

        panelContent.SetActive(true);
        if (headerText) headerText.text = $"Selected Units ({selected.Count})";

        foreach (UnitData unit in selected)
        {
            TowerPortrait slot = Instantiate(iconPrefab, gridContainer);
            slot.Init(unit);
        }
    }
}