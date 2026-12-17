using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class FixedCamera : MonoBehaviour
{
    [Header("Movement")]
    public float panSpeed = 1f;

    [Header("Rotation")]
    public float horizontalRotationSpeed = 175f;
    // public float verticalRotationSpeed = 100f;
    // public float minPitchAngle = 30f;
    // public float maxPitchAngle = 85f;

    [Header("Zoom")]
    public float zoomSpeed = 7.5f;
    public float minZoomDistance = 5f;
    public float maxZoomDistance = 100f;

    private InputAction _moveAction;
    private InputAction _lookAction;
    private InputAction _interactAction;

    private Vector3 _focusPoint;
    // private float _currentPitch;

    void Start()
    {
        _moveAction = InputSystem.actions.FindAction("Move");
        _lookAction = InputSystem.actions.FindAction("Look");
        _interactAction = InputSystem.actions.FindAction("CameraInteract");

        //_currentPitch = transform.eulerAngles.x;
        
        // get focus point for raycast
        Plane groundPlane = new Plane(Vector3.up, Vector3.zero);
        Ray ray = new Ray(transform.position, transform.forward);
        if (groundPlane.Raycast(ray, out var distanceToGround)) 
            _focusPoint = ray.GetPoint(distanceToGround);
    }

    void Update()
    {
        if (UIManager.State != UIManager.UIState.TowerPlaceStore)
        {
            MoveCamera(); // camera movement pe planul XZ
            RotateCamera(); // roteste camera pe planul Y al punctului (orizontal)
            ZoomCamera(); // zoom forward (X) / backward (Z)
        }
    }

    
    
    // regular functions
    void MoveCamera()
    {
        Vector2 moveInput = _moveAction.ReadValue<Vector2>();

        if (moveInput != Vector2.zero)
        {
            Vector3 moveDirection = new Vector3(moveInput.x, 0, moveInput.y);
            
            float scaledSpeed = Vector3.Distance(transform.position, _focusPoint) * panSpeed;
            Vector3 rotatedDirection = Quaternion.Euler(0, transform.eulerAngles.y, 0) * moveDirection;
            Vector3 scaledDirection = scaledSpeed * Time.deltaTime * rotatedDirection;    
            
            transform.Translate(scaledDirection, Space.World);
            _focusPoint += scaledDirection;
        }
    }

    void RotateCamera()
    {
        float lookInput = _lookAction.ReadValue<float>();

        // rotatie stanga / dreapta
        if (lookInput != 0.0f)
            transform.RotateAround(_focusPoint, Vector3.up, lookInput * horizontalRotationSpeed * Time.deltaTime);
        
        // // rotatie sus / jos
        // if (lookInput.y != 0.0f)
        // {
        //     float clampedPitch = Mathf.Clamp(_currentPitch + lookInput.y * verticalRotationSpeed * Time.deltaTime, minPitchAngle, maxPitchAngle);
        //     transform.RotateAround(_focusPoint, transform.right, clampedPitch - _currentPitch);
        //     
        //     _currentPitch = clampedPitch;
        // }
    }

    void ZoomCamera()
    {
        if (EventSystem.current && EventSystem.current.IsPointerOverGameObject()) return;
        
        float zoomInput = _interactAction.ReadValue<float>();
        if (zoomInput != 0.0f)
        {
            float currentDist = Vector3.Distance(transform.position, _focusPoint);
            float targetDist = currentDist - zoomInput * zoomSpeed * currentDist * Time.deltaTime;
            float clampedDist = Mathf.Clamp(targetDist, minZoomDistance, maxZoomDistance);

            Vector3 dir = (transform.position - _focusPoint).normalized;
            transform.position = _focusPoint + dir * clampedDist;
        }
        
        if (zoomInput != 0.0f && Mathf.Abs(transform.forward.y) > 0.001f)
        {
            float scaledSpeed = zoomSpeed * Vector3.Distance(transform.position, _focusPoint);
            float targetY = transform.position.y + (zoomInput * scaledSpeed * Time.deltaTime * transform.forward.y);
            float clampedY = Mathf.Clamp(targetY, minZoomDistance, maxZoomDistance);

            float t = (clampedY - transform.position.y) / transform.forward.y;
            transform.position += transform.forward * t;
        }
        
        if (zoomInput != 0.0f)
        {
            float scaledSpeed = zoomSpeed * Vector3.Distance(transform.position, _focusPoint);
            Vector3 moveDirection = zoomInput * scaledSpeed * Time.deltaTime * transform.forward;
            Vector3 targetPosition = transform.position + moveDirection;
            
            if (Mathf.Abs(transform.forward.y) > 0.001f)
            {
                float clampedY = Mathf.Clamp(targetPosition.y, minZoomDistance, maxZoomDistance);
                float t = (clampedY - transform.position.y) / transform.forward.y;
                transform.position += transform.forward * t;
            }
            
            if (targetPosition.y >= minZoomDistance && targetPosition.y <= maxZoomDistance)
                transform.position = targetPosition;
        }
    }
}