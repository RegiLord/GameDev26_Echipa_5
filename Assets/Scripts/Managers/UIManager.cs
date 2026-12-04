using System;
using UnityEngine;
using UnityEngine.Rendering;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [SerializeField] private GameObject resourcePanel;
    [SerializeField] private GameObject singleSelectPanel;
    [SerializeField] private GameObject multiSelectPanel;
    
    public enum UIState { Null, Default, Dragging, PlacingTower };
    public static UIState State = UIState.Default, PrevState = UIState.Null;

    public static event Action<UIState, UIState> OnUIStateChanged;
    
    
    
    // event functions
    void Awake()
    {
        if (Instance && Instance != this) Destroy(this);
        else Instance = this;
    }

    void Start()
    {
        OnUIStateChanged += HandlePanels;
    }

    void Update()
    {
        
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
    
    

    private void HandlePanels(UIState oldState, UIState newState)
    {
        if (newState != oldState)
        {
            if (newState == UIState.Dragging)
            {
                resourcePanel.SetActive(false);
                singleSelectPanel.SetActive(false);
                multiSelectPanel.SetActive(false);
            }
            if (oldState == UIState.Dragging)
            {
                resourcePanel.SetActive(true);
                singleSelectPanel.SetActive(true);
                multiSelectPanel.SetActive(true);
            }
        }
    }
}
