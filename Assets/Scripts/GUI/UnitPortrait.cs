using UnityEngine;
using UnityEngine.UI;

public class UnitPortrait : MonoBehaviour
{
    [SerializeField] private Image portraitImage;
    private UnitData _unit;

    public void Init(UnitData unit)
    {
        _unit = unit;
        UpdateHue();
    }

    void Update()
    {
        UpdateHue();
    }

    private void UpdateHue()
    {
        if (!_unit || !portraitImage) return;

        float healthPct = Mathf.Clamp01(_unit.HealthModule.Health / _unit.HealthModule.MaxHealth);
        float hue = Mathf.Lerp(0f, 0.33f, healthPct);

        portraitImage.color = Color.HSVToRGB(hue, 0.85f, 0.95f);
    }
}