using TMPro;
using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Panels")]
    [SerializeField] private GameObject resourcePanel;        // states: not MultiSelect
    [SerializeField] private GameObject singleSelectPanel;    // states: Default
    [SerializeField] private GameObject multiSelectPanel;     // states: MultiSelect
    [SerializeField] private TowerStorePanel towerStorePanel; // states: TowerPlaceStore
    
    [Header("Tooltips")]
    [SerializeField] private TMP_Text draggingTooltip;     // states: MultiSelect
    [SerializeField] private TMP_Text towerPlaceTooltip;   // states: TowerPlace(...)
    
    public enum UIState { Null, Default, MultiSelect, TowerPlaceNone, TowerPlaceStore, TowerPlaceTowerSelected };
    public static UIState State = UIState.Null, PrevState;

    public static event Action<UIState, UIState> OnUIStateChanged;

    private InputAction _activateTowerPlacement, _activateTowerStore; 
    
    
    
    // event functions
    void Awake()
    {
        if (Instance && Instance != this) Destroy(this);
        else Instance = this;
        
        OnUIStateChanged += HandlePanels;
    }

    void Start()
    {
        // set ui state to default and set show / hide of ui components
        ChangeState(UIState.Default);

        _activateTowerPlacement = InputSystem.actions.FindAction("UI_Activate_Placement");
        _activateTowerStore = InputSystem.actions.FindAction("UI_Activate_TowerSelector");
    }

    void Update()
    {
        CheckUIUpdates();
    }

    private void OnDestroy()
    {
        OnUIStateChanged -= HandlePanels;
    }


    
    // regular functions
    public static void ChangeState(UIState newState)
    {
        PrevState = State;
        State = newState;
        OnUIStateChanged?.Invoke(PrevState, State);
    }

    private void CheckUIUpdates()
    {
        bool pressedPlaceTowers = _activateTowerPlacement.WasPressedThisFrame();
        bool pressedTowerStore = _activateTowerStore.WasPressedThisFrame();

        // enter / leave tower placement mode
        if (pressedPlaceTowers)
        {
            if (State == UIState.Default)
            {
                ChangeState(UIState.TowerPlaceNone);
            }
            else if (State is UIState.TowerPlaceNone or UIState.TowerPlaceStore or UIState.TowerPlaceTowerSelected)
            {
                ChangeState(UIState.Default);
            }
        }
        
        // enter / leave tower store
        if (pressedTowerStore)
        {
            if (State is UIState.TowerPlaceNone or UIState.TowerPlaceTowerSelected)
            {
                ChangeState(UIState.TowerPlaceStore);
            }
            else if (State == UIState.TowerPlaceStore)
            {
                if (towerStorePanel.SelectedTower is null)
                {
                    ChangeState(UIState.TowerPlaceNone);
                }
                else
                {
                    ChangeState(UIState.TowerPlaceTowerSelected);
                }
            }
        }
    }
    

    // event handlers
    private void HandlePanels(UIState oldState, UIState newState)
    {
        if (newState != oldState)
        {
            // on switching to a state
            switch (newState)
            {
                case UIState.Default:
                {
                    resourcePanel.SetActive(true);
                    singleSelectPanel.SetActive(true);
                    multiSelectPanel.SetActive(true);
                    
                    draggingTooltip.gameObject.SetActive(false);
                    break;
                }
                
                case UIState.MultiSelect:
                {
                    draggingTooltip.gameObject.SetActive(true);
                    break;
                }

                case UIState.TowerPlaceNone:
                {
                    towerPlaceTooltip.gameObject.SetActive(true);
                    towerPlaceTooltip.text = "[TAB] - open / close Tower Store";
                    break;
                }

                case UIState.TowerPlaceStore:
                {
                    towerStorePanel.gameObject.SetActive(true);
                    towerPlaceTooltip.gameObject.SetActive(false);
                    break;
                }

                case UIState.TowerPlaceTowerSelected:
                {
                    towerPlaceTooltip.gameObject.SetActive(true);
                    towerPlaceTooltip.text = "[TAB] - open / close Tower Store\n[Left Click] - Place Selected Tower\n[Right Click] - Cancel Tower Selection";
                    break;
                }
            }
            
            // disable stuff from previous UIs
            switch (oldState)
            {
                case UIState.Default:
                {
                    if (newState == UIState.MultiSelect) resourcePanel.SetActive(false);

                    singleSelectPanel.SetActive(false);
                    multiSelectPanel.SetActive(false);
                    break;
                }

                case UIState.MultiSelect:
                {
                    draggingTooltip.gameObject.SetActive(false);
                    break;
                }
                
                case UIState.TowerPlaceNone:
                {
                    towerPlaceTooltip.gameObject.SetActive(false);
                    break;
                }

                case UIState.TowerPlaceStore:
                {
                    towerStorePanel.gameObject.SetActive(false);
                    if (newState is UIState.TowerPlaceNone or UIState.TowerPlaceTowerSelected) towerPlaceTooltip.gameObject.SetActive(true);
                    break;
                }
            }
        }
    }
}
