using System; // [ADDED] for Action events
using UnityEngine;
using UnityEngine.EventSystems; // [ADDED] for IPointer interfaces
using UnityEngine.UI;
using Utilities;

// [MODIFIED] added pointer hover and click interfaces
public class TowerPortrait : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    [SerializeField] private Image towerIcon;
    private float _towerCost;
    private string _towerName;
    private UnitData _unit;
    private int _index; // [ADDED] stores this portrait's index in TowerList
    
    public GameObject towerPrefab;

    // [ADDED] read-only getters for TowerStoreManager's details panel
    public string TowerName => _towerName;
    public float TowerCost => _towerCost;

    // [ADDED] events listened to by TowerStoreManager
    public event Action<int> OnHoverEnter;
    public event Action<int> OnHoverExit;
    public event Action<int> OnClicked;

    // [MODIFIED] added index parameter
    public void Init(TowerData tower, int index)
    {
        _index = index; // [ADDED]
        towerPrefab = tower.prefab;
        _unit = tower.unitData;

        if (_unit)
        {
            towerIcon.sprite = _unit.UnitStats.UnitIcon;
            _towerName = _unit.UnitStats.UnitName;
            _towerCost = _unit.UnitStats.GetStat(Stat.Cost);
        }
    }

    // [ADDED] pointer event callbacks
    public void OnPointerEnter(PointerEventData eventData) => OnHoverEnter?.Invoke(_index);
    public void OnPointerExit(PointerEventData eventData) => OnHoverExit?.Invoke(_index);
    public void OnPointerClick(PointerEventData eventData) => OnClicked?.Invoke(_index);

    // void Update()
    // {
    // }
    
}