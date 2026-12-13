using TMPro;
using Utilities;
using UnityEngine;
using UnityEngine.EventSystems;

public class ResourceDisplay : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Resource Settings")]
    public GameManager.Resource resourceType;

    [Header("UI References")]
    public TMP_Text valueText;
    public GameObject tooltipPanel;
    public TMP_Text tooltipText;
    
    

    // event functions
    void Start()
    {
        if (tooltipPanel) { tooltipPanel.SetActive(false); }
    }

    void Update()
    {
        if (GameManager.Instance)
        {
            float amount = GameManager.Instance.GetResourceValue(resourceType);
            valueText.text = UtilFuncs.FormatNumber(amount);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (UIManager.State != UIManager.UIState.MultiSelect && tooltipPanel && GameManager.Instance)
        {
            tooltipText.text = GameManager.Instance.GetResourceDetails(resourceType);
            tooltipPanel.SetActive(true);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (tooltipPanel) tooltipPanel.SetActive(false);
    }
}