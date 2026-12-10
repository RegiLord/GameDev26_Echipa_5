using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Unity.VisualScripting;

public class TowerStorePanel : MonoBehaviour
{
    [Header("GUI Elements")]
    [SerializeField] private GameObject panelContent;
    [SerializeField] private TMP_Text headerText;
    [SerializeField] private Transform gridContainer;
    [SerializeField] private TowerPortrait iconPrefab;

    [SerializeField] private List<TowerPortrait> towerList;
    
    [DoNotSerialize] public TowerPortrait SelectedTower = null;
    
    // event functions
    void Awake()
    {
        if (panelContent) panelContent.SetActive(false);
    }

    void Start()
    {
        OpenStore();
    }

    void OnDestroy()
    {
        //SelectionManager.Instance.AfterSelection -= AfterSelect;
    }

    
    
    // regular functions
    private void OpenStore()
    {
        // foreach (Transform child in gridContainer)
        // {
        //     Destroy(child.gameObject);
        // }
        //
        // if (selected == null || selected.Count <= 1)
        // {
        //     panelContent.SetActive(false);
        //     return;
        // }

        if (panelContent) panelContent.SetActive(true);

        // foreach (UnitData unit in selected)
        // {
        //     TowerPortrait slot = Instantiate(iconPrefab, gridContainer);
        //     slot.Init(unit);
        // }
    }
}