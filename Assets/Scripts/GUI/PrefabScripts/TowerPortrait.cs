using UnityEngine;
using UnityEngine.UI;

public class TowerPortrait : MonoBehaviour
{
    [SerializeField] private Image towerIcon;
    [SerializeField] private ulong towerCost;
    [SerializeField] private string towerName;
    private UnitData _unit;

    public void Init(UnitData unit)
    {
        _unit = unit;
        towerIcon.sprite = unit.UnitStats.UnitIcon;
    }

    // void Update()
    // {
    // }
    
}