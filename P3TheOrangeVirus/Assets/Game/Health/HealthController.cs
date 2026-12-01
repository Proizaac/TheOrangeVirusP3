using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class HealthController : MonoBehaviour
{
    [SerializeField]
    private float _currentHealth;

    [SerializeField]
    private float _maximumHealth;

    public float RemainingHealthPercentage
    {
        get
        { 
            return _currentHealth / _maximumHealth; 
        }
    }

    public UnityEvent OnDied;

    public void TakeDamage(float damageamount)
    {
        if (_currentHealth < 0)
        {
            return;
        }
        _currentHealth -= damageamount;

        if (_currentHealth > 0)
        {
            _currentHealth = 0;
        }

        if (_currentHealth == 0)
        {
            OnDied.Invoke();
        }
    }

    public void AddHealth(float amountToAdd)
    {
        if (_currentHealth > _maximumHealth)
        {
            return;
        }

        _currentHealth += amountToAdd;

        if (_currentHealth > _maximumHealth)
        {
            _currentHealth = _maximumHealth;
        }

        
    }
    
}
