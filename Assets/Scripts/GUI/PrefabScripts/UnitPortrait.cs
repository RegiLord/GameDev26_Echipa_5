using UnityEngine;
using UnityEngine.UI;

public class UnitPortrait : MonoBehaviour
{
    [SerializeField] private Image unitIcon;
    [SerializeField] private Image healthbarBackground;
    [SerializeField] private Image healthbarRect;
    private UnitData _unit;

    public void Init(UnitData unit)
    {
        _unit = unit;
        Debug.Log($"{_unit.name} -> {_unit.HealthModule.Health} / {_unit.HealthModule.MaxHealth} HP");
        UpdateHp();
    }

    void Update()
    {
        UpdateHp();
    }

    private void UpdateHp()
    {
        if (!_unit || !unitIcon) return;

        float healthPct = Mathf.Clamp01(_unit.HealthModule.Health / _unit.HealthModule.MaxHealth);
        float hue = Mathf.Lerp(0f, 0.33f, healthPct);
        
        healthbarRect.color = Color.HSVToRGB(hue, 0.85f, 0.95f);
        healthbarRect.rectTransform.anchorMax = new Vector2(healthPct, healthbarRect.rectTransform.anchorMax.y);
    }
}