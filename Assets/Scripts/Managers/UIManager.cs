using TMPro;
using System;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Panels")]
    [SerializeField] private GameObject resourcePanel;
    [SerializeField] private GameObject singleSelectPanel;
    [SerializeField] private GameObject multiSelectPanel;

    [Header("Tooltips")]
    [SerializeField] private TMP_Text draggingTooltip;
    //[SerializeField] private TMP_Text towerPlaceTooltip;
    
    
    
    public enum UIState { Null, Default, Dragging, PlacingTower };
    public static UIState State = UIState.Null, PrevState;

    public static event Action<UIState, UIState> OnUIStateChanged;
    
    
    
    // event functions
    void Awake()
    {
        if (Instance && Instance != this) Destroy(this);
        else Instance = this;
        
        OnUIStateChanged += HandlePanels;
        
    }

    void Start()
    {
        ChangeState(UIState.Default);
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
                
                case UIState.Dragging:
                {
                    draggingTooltip.gameObject.SetActive(true);
                    break;
                }
            }
            
            // disable stuff
            switch (oldState)
            {
                case UIState.Default:
                {
                    resourcePanel.SetActive(false);
                    singleSelectPanel.SetActive(false);
                    multiSelectPanel.SetActive(false);
                    break;
                }

                case UIState.Dragging:
                {
                    draggingTooltip.gameObject.SetActive(false);
                    break;
                }
            }
            
            // if (newState == UIState.Dragging)
            // {
            //     resourcePanel.SetActive(false);
            //     singleSelectPanel.SetActive(false);
            //     multiSelectPanel.SetActive(false);
            //     
            //     draggingTooltip.gameObject.SetActive(true);
            // }
            // else if (oldState == UIState.Dragging)
            // {
            //     resourcePanel.SetActive(true);
            //     singleSelectPanel.SetActive(true);
            //     multiSelectPanel.SetActive(true);
            //
            //     draggingTooltip.gameObject.SetActive(false);
            // }
        }
    }
}
