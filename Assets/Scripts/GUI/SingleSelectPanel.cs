using UnityEngine;
using System.Collections.Generic;

public class SingleSelectPanel : MonoBehaviour
{
    [Header("GUI Elements")]
    public GameObject panelContent;
    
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
        if (selected == null || selected.Count != 1)
        {
            panelContent.SetActive(false);
            return;
        }
        
        if (panelContent) panelContent.SetActive(true);
    }
}
