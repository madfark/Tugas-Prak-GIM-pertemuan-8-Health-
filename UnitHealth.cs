using UnityEngine;
using UnityEngine.Events;

public class UnitHealth : MonoBehaviour
{
    [Header("Data")]
    public UnitData data;

    [Header("From Data")]
    public float _maxHealth;

    [Header("Events")]
    public UnityEvent EventOnDie;

    [Header("Debug")]
    public float currentHealth;

    public float CURRENT_HEALTH
    {
        get => currentHealth;
        set
        {
            if (currentHealth != value)
            {
                // Terjadi perubahan nilai (nilai -> CURRENT_HEALTH)
                OnCurrentHealthChanged(currentHealth, value);
                currentHealth = value;
            }
        }
    }

    void Awake()
    {
        if (data != null) _maxHealth = data.maxHealth;
        CURRENT_HEALTH = _maxHealth;
    }

    private void OnCurrentHealthChanged(float oldHealth, float newHealth)
    {
        if (newHealth <= 0f)
            Die();
    }

    private void Die()
    {
        EventOnDie?.Invoke();
        Destroy(gameObject);
    }

    public void TakeDamage(float damageAmount, Unit attacker = null)
    {
        CURRENT_HEALTH -= damageAmount;

        Unit myUnit = GetComponent<Unit>();
        if (myUnit != null)
        {
            myUnit.OnDamageTaken(attacker);
            myUnit.PlayVoice(VoiceEventType.HitSFX);
        }
    }
}

