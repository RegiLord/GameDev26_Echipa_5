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
        if (tooltipPanel && GameManager.Instance)
        {
            tooltipText.text = GameManager.Instance.GetResourceDetails(resourceType);
            tooltipPanel.SetActive(true);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (tooltipPanel)
            tooltipPanel.SetActive(false);
    }

    private string FormatNumber(float num)
    {
        if (num >= 1000000) return (num / 1000000f).ToString("0.#") + "M";
        return num.ToString("#,0");
    }
}