using System;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class SelectionManager : MonoBehaviour
{
    public static SelectionManager Instance { get; private set; }
    
    public event Action<List<UnitData>> AfterSelection;
 
    public GameObject selectionBoxObject;
    public LineRenderer selectionBorder;
    public Transform selectionQuad;
    public float yOffset = 0.1f;
    public Camera mainCamera;

    private int _groundLayer;

    private bool _isMouseDown, _isDragging;
    private Vector2 _mouseStartPos;

    private readonly List<UnitData> _currentlySelected = new();
    private Vector3 _dragStartPos;
    private Vector3 _dragEndPos;

    private Collider[] _colliders;
    

    // event functions
    void Awake()
    {
        if (Instance && Instance != this) Destroy(this);
        else Instance = this;
    }

    void Start()
    {
        _isMouseDown = false;
        _isDragging = false;
        _groundLayer = LayerMask.NameToLayer("Ground");

        if (!mainCamera) mainCamera = Camera.main;
        if (selectionBoxObject) selectionBoxObject.SetActive(false);
    }

    void Update()
    {
        if (UIManager.State is UIManager.UIState.Default or UIManager.UIState.MultiSelect)
        {
            Vector2 mousePos = Mouse.current.position.ReadValue();

            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                _isMouseDown = true;
                _mouseStartPos = mousePos;
            }
            else if (_isMouseDown)
            {
                if (!_isDragging && (mousePos - _mouseStartPos).sqrMagnitude > 25)
                {
                    _isDragging = true;
                    UIManager.ChangeState(UIManager.UIState.MultiSelect);
                    if (selectionBoxObject) selectionBoxObject.SetActive(true);

                    Ray ray = mainCamera.ScreenPointToRay(_mouseStartPos);
                    if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, 1 << _groundLayer))
                    {
                        _dragStartPos = hit.point;
                        _dragEndPos = hit.point;
                    }
                }
                
                if (_isDragging)
                {
                    //_mouseStartPos = mainCamera.WorldToScreenPoint(_dragStartPos);
                    MultiSelect(mousePos);
                }
            }
            
            if (Mouse.current.leftButton.wasReleasedThisFrame)
            {
                if (!_isDragging) SingleSelect(mousePos);
                else AfterSelection?.Invoke(_currentlySelected); // multi-select (for easier selection)
                
                // Reset variables
                _isMouseDown = false;
                _isDragging = false;
                _dragStartPos = Vector3.zero;
                _dragEndPos = Vector3.zero;
                UIManager.ChangeState(UIManager.UIState.Default);
                if (selectionBoxObject) selectionBoxObject.SetActive(false);
            }
        }
    }
    
    

    // regular functions
    void SingleSelect(Vector2 mousePos)
    {
        ClearSelected();
        
        Ray ray = mainCamera.ScreenPointToRay(mousePos);
        if (Physics.Raycast(ray, out RaycastHit hit)) //, Mathf.Infinity, 1 << _defaultLayer
        {
            if (hit.collider.gameObject.TryGetComponent(out UnitData ud))
            {
                if (ud.TeamID == TeamID.Player)
                {
                    ud.Select();
                    _currentlySelected.Add(ud);
                }
            }
        }
        
        AfterSelection?.Invoke(_currentlySelected);
    }

    void MultiSelect(Vector2 endPos)
    {
        // Asta de modificat, la multi select poate selecta doar TeamID Player
        // De asemenea sa foloseasca grid manager-ul petnru a lua unituri
        // Cum? (Tragi un ray de la start pos la ground si endPos la ground si iei toateIk uniturile din acel rectangle
        // Poti creea tu functia dupa ce intelegi grid manager-ul

        // Multi-Select sa fie doar pe Player ID + asa scapam si de acest dictionar si de taota clasa SelectableUnit
        // Care va fi inlocuita de UnitData

        Ray ray = mainCamera.ScreenPointToRay(endPos);
        if (Physics.Raycast(ray, out RaycastHit hitEnd, Mathf.Infinity, 1 << _groundLayer))
            _dragEndPos = hitEnd.point;

        Vector3 minPos = Vector3.Min(_dragStartPos, _dragEndPos), maxPos = Vector3.Max(_dragStartPos, _dragEndPos);
        UpdateSelectionBox(Rect.MinMaxRect(minPos.x, minPos.z, maxPos.x, maxPos.z));
        
        ClearSelected();
        Vector3 boxHalfExtents = (maxPos - minPos) * 0.5f;
        boxHalfExtents.y = 50f;
        
        _colliders = Physics.OverlapBox((minPos + maxPos) * 0.5f, boxHalfExtents, Quaternion.identity);
        foreach (Collider col in _colliders)
        {
            if (col.TryGetComponent(out UnitData ud))
            {
                if (ud.TeamID != TeamID.Player) continue;
                
                if (!_currentlySelected.Contains(ud))
                {
                    ud.Select();
                    _currentlySelected.Add(ud);
                }
            }
        }
    }
    
    private void UpdateSelectionBox(Rect rect)
    {
        if (selectionBorder)
        {
            selectionBorder.positionCount = 4;
            selectionBorder.SetPosition(0, new Vector3(rect.xMin, yOffset, rect.yMin));
            selectionBorder.SetPosition(1, new Vector3(rect.xMin, yOffset, rect.yMax));
            selectionBorder.SetPosition(2, new Vector3(rect.xMax, yOffset, rect.yMax));
            selectionBorder.SetPosition(3, new Vector3(rect.xMax, yOffset, rect.yMin));
        }

        if (selectionQuad)
        {
            selectionQuad.position = new Vector3(rect.center.x, yOffset, rect.center.y);
            selectionQuad.localScale = new Vector3(rect.width, rect.height, 1f);
        }
    }
    
    private void ClearSelected()
    {
        foreach (UnitData un in _currentlySelected)
        {
            if (un) un.Deselect();
        }
        _currentlySelected.Clear();
    }
}




// using System;
// using UnityEngine;
// using UnityEngine.InputSystem;
// using System.Collections.Generic;
//
// public class SelectionManager : MonoBehaviour
// {
//     public static SelectionManager Instance { get; private set; }
//     public event Action<List<UnitData>> OnSelectionChanged;
//     public RectTransform selectionBox;
//     public Camera mainCamera;
//     
//     private int _groundLayer;
//     private Camera _mainCamera;
//
//     private bool _isMouseDown, _isDragging;
//     private Vector2 _mouseStartPos;
//
//     private readonly List<UnitData> _currentlySelected = new();
//     private Vector3 _dragStartPos;
//     
//     private readonly List<Bounds> _debugUnitBounds = new();
//     private Rect _debugGroundRect;
//     
//     // event functions
//     void Awake()
//     {
//         if (Instance != null && Instance != this)
//             Destroy(this);
//         else
//             Instance = this;
//     }
//
//     void Start()
//     {
//         _isMouseDown = false;
//         _isDragging = false;
//         _mainCamera = Camera.main;
//         _groundLayer = LayerMask.NameToLayer("Ground");
//     }
//     
//     void Update()
//     {
//         Vector2 mousePos = Mouse.current.position.ReadValue();
//
//         if (Mouse.current.leftButton.wasPressedThisFrame)
//         {
//             _isMouseDown = true;
//             _mouseStartPos = mousePos;
//             //selectionBox.sizeDelta = Vector2.zero;
//             //selectionBox.anchoredPosition = mousePos;
//         }
//
//         if (_isMouseDown)
//         {
//             if (!_isDragging && Vector2.Distance(mousePos, _mouseStartPos) > 1)
//             {
//                 _isDragging = true;
//                 //selectionBox.gameObject.SetActive(true);
//                 Ray ray = _mainCamera.ScreenPointToRay(_mouseStartPos);
//                 if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, 1 << _groundLayer))
//                     _dragStartPos = hit.point;
//             }
//
//             if (_isDragging)
//             {
//                 _mouseStartPos = _mainCamera.WorldToScreenPoint(_dragStartPos);
//
//                 Vector2 newPos = mousePos - _mouseStartPos;
//                 //selectionBox.sizeDelta = new Vector2(Mathf.Abs(newPos.x), Mathf.Abs(newPos.y));
//                 //selectionBox.anchoredPosition = (_mouseStartPos + mousePos) / 2;
//                 //if (Vector2.Distance(mousePos, _mouseStartPos) > 1)
//                 MultiSelect(mousePos);
//             }
//         }
//
//         if (Mouse.current.leftButton.wasReleasedThisFrame)
//         {
//             if (!_isDragging)
//                 SingleSelect(mousePos);
//             
//             // Reset variables
//             _isMouseDown = false;
//             _isDragging = false;
//             _dragStartPos = Vector3.zero;
//             //selectionBox.gameObject.SetActive(false);
//         }
//     }
//     
//     // regular functions
//     void SingleSelect(Vector2 mousePos)
//     {
//         ClearSelected();
//         Ray ray = _mainCamera.ScreenPointToRay(mousePos);
//         if (Physics.Raycast(ray, out RaycastHit hit)) //, Mathf.Infinity, 1 << _defaultLayer
//         {
//             if (hit.collider.gameObject.TryGetComponent(out UnitData ud))
//             {
//                 if (ud.TeamID == TeamID.Player)
//                 {
//                     ud.Select();
//                     _currentlySelected.Add(ud);
//                 }
//             }
//         }
//
//         OnSelectionChanged?.Invoke(_currentlySelected);
//     }
//
//
//     void MultiSelect(Vector2 endPos)
//     {
//         // Asta de modificat, la multi select poate selecta doar TeamID Player
//         // De asemenea sa foloseasca grid manager-ul petnru a lua unituri
//         // Cum? (Tragi un ray de la start pos la ground si endPos la ground si iei toateIk uniturile din acel rectangle
//         // Poti creea tu functia dupa ce intelegi grid manager-ul
//
//         // Multi-Select sa fie doar pe Player ID + asa scapam si de acest dictionar si de taota clasa SelectableUnit
//         // Care va fi inlocuita de UnitData
//
//         Vector3 dragEndPos = Vector3.zero;
//         Ray ray = _mainCamera.ScreenPointToRay(endPos);
//         if (Physics.Raycast(ray, out RaycastHit hitEnd, Mathf.Infinity, 1 << _groundLayer))
//             dragEndPos = hitEnd.point;
//         
//         Vector3 minPos = Vector3.Min(_dragStartPos, dragEndPos), maxPos = Vector3.Max(_dragStartPos, dragEndPos);
//         Rect groundRect = Rect.MinMaxRect(minPos.x, minPos.z, maxPos.x, maxPos.z);
//         _debugGroundRect = groundRect;
//         ClearSelected();
//         _debugUnitBounds.Clear();
//
//         Vector3 boxHalfExtents = (maxPos - minPos) * 0.5f;
//         boxHalfExtents.y = 50f;
//         
//         Collider[] colliders = Physics.OverlapBox((minPos + maxPos) * 0.5f, boxHalfExtents, Quaternion.identity);
//         foreach (Collider col in colliders)
//         {
//             if (col.TryGetComponent(out UnitData ud) || (ud = col.GetComponentInParent<UnitData>()))
//             {
//                 if (ud.TeamID != TeamID.Player) continue;
//                 
//                 if (!_currentlySelected.Contains(ud))
//                 {
//                     ud.Select();
//                     _currentlySelected.Add(ud);
//                     _debugUnitBounds.Add(col.bounds);
//                 }
//             }
//         }
//
//         // var units = GridManager.Instance.GetUnits(_dragStartPos, dragEndPos);
//         //
//         // foreach (UnitData ud in units)
//         // {
//         // if (ud.TeamID != TeamID.Player) continue;
//         //
//         // if (ud.TryGetComponent(out Collider col))
//         // {
//         // if (groundRect.Overlaps(Rect.MinMaxRect(col.bounds.min.x, col.bounds.min.z, col.bounds.max.x, col.bounds.max.z)))
//         // {
//         // ud.Select();
//         // _currentlySelected.Add(ud);
//         // _debugUnitBounds.Add(col.bounds);
//         // }
//         // }
//         // }
//
//         OnSelectionChanged?.Invoke(_currentlySelected);
//     }
//
//     private void OnDrawGizmos()
//     {
//         if (!_isDragging) return;
//
//         // 1. Draw the 2D ground selection rectangle (slightly above ground at y = 0.1)
//         Vector3 selCenter = new Vector3(_debugGroundRect.center.x, 0.1f, _debugGroundRect.center.y);
//         Vector3 selSize = new Vector3(_debugGroundRect.width, 0.05f, _debugGroundRect.height);
//
//         Gizmos.color = new Color(0f, 1f, 0f, 0.25f);
//         Gizmos.DrawCube(selCenter, selSize);
//         Gizmos.color = Color.green;
//         Gizmos.DrawWireCube(selCenter, selSize);
//         
//         // 2. Draw each checked unit's 3D collider bounds AND its ground projection
//         foreach (Bounds b in _debugUnitBounds)
//         {
//             // Full 3D collider bounds (yellow)
//             Gizmos.color = Color.yellow;
//             Gizmos.DrawWireCube(b.center, b.size);
//
//             // Ground-projected footprint (cyan, at y = 0.15 so it's visible even if unit is underground)
//             Vector3 projCenter = new Vector3(b.center.x, 0.15f, b.center.z);
//             Vector3 projSize = new Vector3(b.size.x, 0.05f, b.size.z);
//
//             Gizmos.color = new Color(0f, 1f, 1f, 0.35f);
//             Gizmos.DrawCube(projCenter, projSize);
//             Gizmos.color = Color.cyan;
//             Gizmos.DrawWireCube(projCenter, projSize);
//         }
//     }
//
//     private void ClearSelected()
//     {
//         foreach (UnitData un in _currentlySelected)
//         {
//             if (un) un.Deselect();
//         }
//         _currentlySelected.Clear();
//     }
// }