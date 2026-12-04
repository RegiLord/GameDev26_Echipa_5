using TMPro;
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

    private string[] _numberTexts = { "", "K", "M", "B", "T", "Q" };
    
    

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
            valueText.text = FormatNumber(amount);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (UIManager.State != UIManager.UIState.Dragging && tooltipPanel && GameManager.Instance)
        {
            tooltipText.text = GameManager.Instance.GetResourceDetails(resourceType);
            tooltipPanel.SetActive(true);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (tooltipPanel) tooltipPanel.SetActive(false);
    }

    private string FormatNumber(float num)
    {
        ulong cap = 1000, cap_short = 1;

        for (int i = 0; i < _numberTexts.Length; i++)
        {
            if (num < cap) return (num / cap_short).ToString("#.00") + _numberTexts[i];

            cap *= 1000;
            cap_short *= 1000;
        }
        return num.ToString("#.00");
    }
}