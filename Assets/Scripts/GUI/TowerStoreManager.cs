using TMPro;
using System;
using UnityEngine;
using UnityEngine.UI; // [ADDED] for hoverCursor Image and GridLayoutGroup
using Utilities; // [ADDED] for UtilFuncs.FormatNumber
using System.Collections.Generic;
using UnityEngine.InputSystem;

[Serializable]
public struct TowerData
{
    public GameObject prefab;
    public UnitData unitData;
}

public class TowerStoreManager : MonoBehaviour
{
    public static TowerStoreManager Instance { get; private set; }

    [Header("GUI Elements")]
    public GameObject storePanel;
    public TMP_Text headerText;
    public Transform gridContainer;
    public TowerPortrait iconPrefab;

    // [ADDED] Hover cursor and tower details panel references
    [Header("Hover Cursor")]
    public Image hoverCursor;
    public float cursorSmoothSpeed = 18f;
    public int fallbackGridColumns = 4;

    [Header("Tower Details Panel")]
    public GameObject towerDetailsPanel;
    public TMP_Text towerDetailsName;
    public TMP_Text towerDetailsCost;

    public List<TowerData> towerPrefabsList;
    
    [NonSerialized] public List<TowerPortrait> TowerList = new List<TowerPortrait>();

    private int _selectedIndex = -1;
    private int _hoveredIndex = -1; // [ADDED] tracks currently hovered portrait
    private bool _isOpen = false; // [ADDED] gates Update() input/cursor logic

    // [MODIFIED] added upper-bound check so it won't throw after CloseStore() clears TowerList
    public TowerPortrait SelectedTower => (_selectedIndex >= 0 && _selectedIndex < TowerList.Count) ? TowerList[_selectedIndex] : null;
    // [ADDED] safe way to read the chosen prefab even after CloseStore() destroys the portraits
    public GameObject SelectedTowerPrefab => (_selectedIndex >= 0 && _selectedIndex < towerPrefabsList.Count) ? towerPrefabsList[_selectedIndex].prefab : null;

    private InputAction _moveAction;
    
    
    // event functions
    void Awake()
    {
        if (Instance && Instance != this) Destroy(this);
        else Instance = this;

        _moveAction = InputSystem.actions.FindAction("Move");
        
        if (storePanel) storePanel.SetActive(false);
        if (towerDetailsPanel) towerDetailsPanel.SetActive(false); // [ADDED]
        if (hoverCursor) hoverCursor.gameObject.SetActive(false); // [ADDED]
    }

    // [ADDED] handles WASD/Enter navigation and smooth cursor lerping while store is open
    void Update()
    {
        if (!_isOpen || TowerList.Count == 0) return;

        HandleKeyboardNavigation();
        UpdateCursorPosition();
    }

    // void Start()
    // {
    //     OpenStore();
    // }

    // void OnDestroy()
    // {
    //     //SelectionManager.Instance.AfterSelection -= AfterSelect;
    // }

    
    
    // regular functions
    public void OpenStore()
    {
        // [ADDED] reset state in case OpenStore is called again
        _isOpen = true;
        _hoveredIndex = -1;
        if (towerDetailsPanel) towerDetailsPanel.SetActive(false);
        if (hoverCursor) hoverCursor.gameObject.SetActive(false);

        if (storePanel) storePanel.SetActive(true);

        // [MODIFIED] switched foreach to for-loop so each portrait gets its index
        for (int i = 0; i < towerPrefabsList.Count; i++)
        {
            TowerPortrait portrait = Instantiate(iconPrefab, gridContainer);
            portrait.Init(towerPrefabsList[i], i); // [MODIFIED] pass index

            // [ADDED] subscribe to hover and click events from the portrait
            portrait.OnHoverEnter += HoverTower;
            portrait.OnHoverExit += UnhoverTower;
            portrait.OnClicked += SelectTower;

            TowerList.Add(portrait);
        }
    }

    public void CloseStore()
    {
        // [ADDED] reset open/hover state
        _isOpen = false;
        _hoveredIndex = -1;

        foreach (Transform child in gridContainer)
        {
            Destroy(child.gameObject);
        }
        TowerList.Clear(); // [ADDED] prevent destroyed portraits from staying in the list
        
        if (hoverCursor) hoverCursor.gameObject.SetActive(false); // [ADDED]
        if (towerDetailsPanel) towerDetailsPanel.SetActive(false); // [ADDED]
        if (storePanel) storePanel.SetActive(false);
    }

    // [ADDED] --- Hover, selection, cursor movement, and WASD navigation ---
    private void HoverTower(int index)
    {
        if (index < 0 || index >= TowerList.Count) return;

        _hoveredIndex = index;
        TowerPortrait target = TowerList[index];

        if (towerDetailsPanel) towerDetailsPanel.SetActive(true);
        if (towerDetailsName) towerDetailsName.text = target.TowerName;
        if (towerDetailsCost) towerDetailsCost.text = UtilFuncs.FormatNumber(target.TowerCost);

        if (hoverCursor && !hoverCursor.gameObject.activeSelf)
        {
            hoverCursor.gameObject.SetActive(true);
            hoverCursor.transform.position = target.transform.position;
        }
    }

    private void UnhoverTower(int index)
    {
        if (_hoveredIndex != index) return;

        _hoveredIndex = -1;

        if (hoverCursor) hoverCursor.gameObject.SetActive(false);
        if (towerDetailsPanel) towerDetailsPanel.SetActive(false);
    }

    private void SelectTower(int index)
    {
        if (index < 0 || index >= TowerList.Count) return;

        _selectedIndex = index;
        CloseStore();
    }

    private void HandleKeyboardNavigation()
    {
        int columns = GetGridColumns();
        int nextIndex = _hoveredIndex;
        
        Vector2 moveInput = _moveAction.ReadValue<Vector2>();

        if (moveInput.x > 0.0f)
            nextIndex = _hoveredIndex == -1 ? 0 : (_hoveredIndex + 1) % TowerList.Count;
        else if (moveInput.x < 0.0f)
            nextIndex = _hoveredIndex == -1 ? 0 : (_hoveredIndex - 1 + TowerList.Count) % TowerList.Count;
        else if (moveInput.y < 0.0f)
            nextIndex = _hoveredIndex == -1 ? 0 : Mathf.Min(_hoveredIndex + columns, TowerList.Count - 1);
        else if (moveInput.y > 0.0f)
            nextIndex = _hoveredIndex == -1 ? 0 : Mathf.Max(_hoveredIndex - columns, 0);

        if (nextIndex != _hoveredIndex)
            HoverTower(nextIndex);

        if (_hoveredIndex != -1 && Mouse.current.leftButton.wasPressedThisFrame)//(Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)))
            SelectTower(_hoveredIndex);
    }

    private void UpdateCursorPosition()
    {
        if (!hoverCursor || !hoverCursor.gameObject.activeSelf || _hoveredIndex < 0 || _hoveredIndex >= TowerList.Count)
            return;

        Vector3 targetPos = TowerList[_hoveredIndex].transform.position;
        float t = 1f - Mathf.Exp(-cursorSmoothSpeed * Time.unscaledDeltaTime);
        hoverCursor.transform.position = Vector3.Lerp(hoverCursor.transform.position, targetPos, t);
    }

    private int GetGridColumns()
    {
        if (gridContainer && gridContainer.TryGetComponent<GridLayoutGroup>(out var grid) &&
            grid.constraint == GridLayoutGroup.Constraint.FixedColumnCount)
        {
            return Mathf.Max(1, grid.constraintCount);
        }
        return Mathf.Max(1, fallbackGridColumns);
    }
}