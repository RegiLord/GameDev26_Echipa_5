using System;
using System.Collections.Generic;
using System.Linq;
using Mono.Collections.Generic;
using NUnit.Framework.Constraints;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class TowerPlacer : MonoBehaviour
{
    public static TowerPlacer Instance { get; private set; }
    
    [Header("Settings")]
    // PUBLIC VARIABLES
    public float interactDistance = 100;
    public float rotateAngle = 15f;
    public float placementRadius = 50.0f;
    public LayerMask interactableLayer;

    [Header("Materials")] 
    public Material acceptedMaterial;
    public Material rejectedMaterial;

    [Header("Debug")] public bool debug = false;
    public GameObject tower;
    
    // PLACEMENT ZONE
    private GameObject placementZone;
    
    // INPUT VARIABLES
    private InputAction interactAction;
    private InputAction rotateAction;
    private InputAction rejectAction;

    private Camera mainCamera;
    //PUBLIC EVENTS
    public delegate void TemplateFunction();

    public static event TemplateFunction StartedPlacement;
    public static event TemplateFunction ExitedPlacement;
    public static event TemplateFunction TowerPlaced;
    public static event TemplateFunction TowerRejected;

    // TOWER PLACEMENT VARIABLES
    private bool placementMode = false;
    
    private bool? canPlace = null;
    private GameObject towerPlacement;
    private Collider towerCollider;
    private UnitData towerData;
    private AIController towerAI;

    private MeshRenderer[] renderers;
    private Material[][] originalMaterials;
    
    
    void Awake()
    {
        if (Instance is null)
            Instance = this;
        else 
            Destroy(this);
        
        // Initialize InputActions
        interactAction = InputSystem.actions.FindAction("Interact");
        rotateAction = InputSystem.actions.FindAction("Rotate");
        rejectAction = InputSystem.actions.FindAction("Reject");
        
        mainCamera = Camera.main;

        placementZone = transform.GetChild(0).gameObject;
        placementZone.SetActive(false);
        placementZone.transform.localScale = new Vector3(placementRadius * 2, 0.3f, placementRadius * 2) ;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (debug)
            EnterPlacementMode(tower);
    }

    // Update is called once per frame
    void Update()
    {
        if (!placementMode)
            return;

        if (towerPlacement is null)
        {
            Debug.LogError("In placement mode but no tower!!");
            return;
        }

        // Send ray for next location
        Ray ray = mainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
        Physics.Raycast(ray, out RaycastHit hit, interactDistance, interactableLayer);

        bool newCanPlace = true;

        // If it hits the interactableLater, it moves to the hit point
        if (hit.collider is not null)
        {
            towerPlacement.transform.position = hit.point;
            
            Vector2 origin = new Vector2(transform.position.x, transform.position.z);
            Vector2 hit2D = new Vector2(hit.point.x, hit.point.z);
            
            if (Vector2.Distance(origin, hit2D) > placementRadius)
                newCanPlace = false;
            else 
                if (towerCollider is not null)
                {
                    var colliderBounds = towerCollider.bounds;

                    Collider[] overlapResults = new Collider[2];
                    var colliders = Physics.OverlapBoxNonAlloc(
                        colliderBounds.center,
                        colliderBounds.extents,
                        overlapResults,
                        towerPlacement.transform.rotation,
                        -1,
                        QueryTriggerInteraction.Ignore);

                    if (colliders > 0)
                    {
                        newCanPlace = false;
                        Debug.Log(overlapResults[0].gameObject.name);
                    }
                }
        }
        else
            newCanPlace = false;
        // Should now check if it is in an acceptable place or not
        
        
        UpdateTowerMaterials(newCanPlace);
    }

    private void OnInteract(InputAction.CallbackContext context)
    {
        if (placementMode && towerPlacement is not null && canPlace == true)
            AcceptPlacement();
    }

    private void OnReject(InputAction.CallbackContext context)
    {
        if (placementMode && towerPlacement is not null)
            RejectPlacement();
    }

    private void OnRotate(InputAction.CallbackContext context)
    {
        if (placementMode && towerPlacement is not null)
            towerPlacement.transform.Rotate(0, rotateAngle, 0, Space.World);
    }
    

    private void EnterPlacementMode(GameObject tower)
    {
        placementMode = true;
        placementZone.SetActive(true);

        towerPlacement = Instantiate(tower);
        towerCollider = towerPlacement.GetComponent<Collider>();
        towerData = towerPlacement.GetComponent<UnitData>();
        towerAI = towerPlacement.GetComponent<AIController>();
        
        if (towerCollider)
            towerCollider.isTrigger = true;
        if (towerData)
            towerData.enabled = false;
        if (towerAI)
            towerAI.enabled = false;
        
        
        renderers = towerPlacement.GetComponentsInChildren<MeshRenderer>();
        originalMaterials =  new Material[renderers.Length][];

        for (int i = 0; i < renderers.Length; i++)
        {
            originalMaterials[i] = renderers[i].sharedMaterials;
        }
        changeMaterial(acceptedMaterial);
        
        // Subscribe input events
        interactAction.performed += OnInteract;
        rotateAction.performed += OnRotate;
        rejectAction.performed += OnReject;
        
        if (StartedPlacement is not null)
            StartedPlacement();
    }

    private void ExitPlacementMode()
    {   
        placementMode = false;
        placementZone.SetActive(false);
        
        // Remove input events
        interactAction.performed -= OnInteract;
        rotateAction.performed -= OnRotate;
        rejectAction.performed -= OnReject;
        
        if (ExitedPlacement is not null)
            ExitedPlacement();
    }
    private void AcceptPlacement()
    {
        if (towerCollider is not null)
            towerCollider.isTrigger = false;
        
        if (towerData)
            towerData.enabled = true;
        if (towerAI)
            towerAI.enabled = true;
        
        restoreMaterials();
        
        if (TowerPlaced is not null)
            TowerPlaced();

        towerPlacement = null;
        
        ExitPlacementMode();
    }
    private void RejectPlacement()
    {
        Destroy(towerPlacement);
        
        if (TowerRejected is not null)
            TowerRejected();
        
        towerPlacement = null;
        
        ExitPlacementMode();
    }

    private void UpdateTowerMaterials(bool newCanPlace)
    {
        if (canPlace == newCanPlace)
            return;
        
        canPlace = newCanPlace;
        
        if (canPlace == true)
            changeMaterial(acceptedMaterial);
        else 
            changeMaterial(rejectedMaterial);
    }

    void changeMaterial(Material material)
    {
        foreach (var renderer in renderers)
        {
            var materials = renderer.sharedMaterials;
            
            for (int i = 0; i <  materials.Length; i++)
                materials[i] = material;
            
            renderer.sharedMaterials = materials;
        }
    }
    private void restoreMaterials()
    {
        for (int i = 0; i < renderers.Length; i++)
            renderers[i].sharedMaterials = originalMaterials[i];
    }
    
}
