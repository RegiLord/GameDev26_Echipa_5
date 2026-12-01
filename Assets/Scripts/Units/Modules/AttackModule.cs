using System;
using System.Threading;
using UnityEngine;
using Utilities;

public class AttackModule : Module
{
    bool inCooldown = false;
    
    public float Attack
    {
        get => stats.GetStat(Stat.Attack);
    }
    public float AttackSpeed
    {
        get => stats.GetStat(Stat.AttackSpeed);
    }
    public float AttackRange
    {
        get => stats.GetStat(Stat.AttackRange);
    }
    public bool InCooldown => inCooldown;
    
    public event Action<float> OnAttack;
    public event Action<GameObject> OnAttackTarget;
    
    public void AttackTarget(GameObject target)
    {
        //float distance = Vector3.Distance(transform.position, target.transform.position);
        // Temporary chance distance from position to position, to position to closest point collider
        var collider = target.GetComponent<Collider>();

        if (collider is null)
            return;
        float distance = Vector3.Distance(transform.position, collider.ClosestPoint(transform.position));
        
        if (distance > AttackRange)
            return; // OUT OF RANGE
        
        HealthModule healthModule = target.GetComponent<HealthModule>();
        if (!healthModule)
            return; // CANT ATTACK TARGET WITHOUT HEALTH
        
        if (inCooldown)
            return; // MUST WAIT BETWEEN ATTACKS

        inCooldown = true;
        OnAttack?.Invoke(Attack);
        OnAttackTarget?.Invoke(target);
        
        // momentarily a naive implementation mainly for debugging
        healthModule.TakeDamage(Attack);
        
        Invoke( nameof(resetCooldown), 1.0f / AttackSpeed);
    }
    
    private void resetCooldown()
    {
        inCooldown = false;
    }
}