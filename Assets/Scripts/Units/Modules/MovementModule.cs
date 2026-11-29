using System;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class MovementModule : Module
{
    [SerializeField] private float speed;
    
    public float Speed
    {
        get => speed; 
        set => speed = value;
    }
    public bool IsMoving => startedMoving;
    public Vector3 Destination => destination;
    
    public event Action TargetReached;
    
    private bool startedMoving = false;
    private Vector3 destination;
    private float stopRange;
    private NavMeshAgent navMeshAgent;

    void Awake()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
        navMeshAgent.speed = speed;
    }
    
    public bool MoveTo(Vector3 destination, float stopRange)
    {
        float distance = Vector3.Distance(transform.position, destination);
        if (distance <= stopRange)
        {
            TargetReached?.Invoke();
            navMeshAgent.ResetPath();
            return true; // Has reached destination
        }
        
        navMeshAgent.isStopped = false;
        navMeshAgent.SetDestination(destination);
        this.destination = destination;
        this.stopRange = stopRange;
        startedMoving = true;
        return false;   // Still has to move
    }

    void Update()
    {
        if (!startedMoving)
            return;
        
        float distance = Vector3.Distance(transform.position, destination);
        if (distance <= stopRange)
        {
            startedMoving = false;
            navMeshAgent.ResetPath();
            TargetReached?.Invoke();
        }
    }
}
