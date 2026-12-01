using System;
using UnityEngine;
using Utilities;

public class HealthModule : Module
{
    private float health;
    public float Health
    {
        get { return health; }
        set { health = Mathf.Clamp(value, 0, MaxHealth); }
    }
    public float MaxHealth
    {
        get => stats.GetStat(Stat.MaxHealth);
    }
    
    private bool dead;
    public bool IsDead => dead;

    void Awake()
    {
        base.Awake();
        Health = MaxHealth;
    }
    
    public event Action<float, float> HealthChanged;
    public event Action OnDeathEvent;
    public virtual void TakeDamage(float damage)
    {
        if (IsDead)
            return;
        if (damage == 0)
            return;
        
        health -= damage;
        if (health <= 0)
        {
            health = 0;
            dead = true;
            
            OnDeathEvent?.Invoke();
            OnDeath();
        }
        
        HealthChanged?.Invoke(health, MaxHealth);
    }
    public virtual void OnDeath()
    {
        // Momentarily a naive implementation for debugging purposes
        var unitData = GetComponent<UnitData>();
        if (unitData)
            unitData.enabled = false;
        var ai = GetComponent<AIController>();
        if (ai) 
            ai.enabled = false;
        
        Destroy(gameObject, 3.0f);
    }
}