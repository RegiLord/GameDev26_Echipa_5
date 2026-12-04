using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UnitStatBlock : MonoBehaviour
{
    [SerializeField] private Image statIcon;
    [SerializeField] private TMP_Text statText;
    private UnitData _unit;

    public void Init(UnitData unit, Sprite icon, string text)
    {
        _unit = unit;
        statIcon.sprite = icon;
        statText.text = text;
    }
}
