using UnityEngine;
using UnityEngine.Events;

public class HealthController : MonoBehaviour
{
    [SerializeField] private float _currentHealth;

    [SerializeField] private float _maximumhealth;
    public static HealthController Instance;

    private void Awake()
    {
        Instance = this;
    }

    public float RemainingHealtPercentage
    {
        get
        {
            return _currentHealth / _maximumhealth;
        }
    }

    public UnityEvent OnDied;

    public UnityEvent OnHealthChanged;

    public void Heal(int value)
    {
        _currentHealth += value;

        if (_currentHealth > _maximumhealth)
        {
            _currentHealth = _maximumhealth;
        }
        OnHealthChanged.Invoke();
    }

    public void TakeDamage(float damageAmount)
    {
        if (_currentHealth == 0)
        {
            return;
        }

        _currentHealth -= damageAmount;
                
        OnHealthChanged.Invoke();

        if (_currentHealth < 0)
        {
            _currentHealth = 0;
        }

        if (_currentHealth == 0)
        {
            OnDied.Invoke();
        }
    }
}
