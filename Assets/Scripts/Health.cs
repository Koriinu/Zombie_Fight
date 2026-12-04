using UnityEngine;
using UnityEngine.Events;

// Put this on anything that can take damage: the player, zombies, target cubes.
public class Health : MonoBehaviour
{
    [SerializeField, Min(1f)] float maxHealth = 100f;

    // Hook these up in the Inspector (e.g. destroy the object, play a sound, show Game Over).
    public UnityEvent<float, float> onHealthChanged; // (current, max)
    public UnityEvent onDamaged;
    public UnityEvent onDied;

    [SerializeField] float current;
    public float Current { get => current; private set => current = value; }
    public float Max => maxHealth;
    public bool IsDead { get; private set; }

    void Awake()
    {
        Current = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        if (IsDead || amount <= 0f) return;

        Current = Mathf.Max(0f, Current - amount);
        onDamaged.Invoke();
        onHealthChanged.Invoke(Current, maxHealth);

        if (Current <= 0f)
        {
            IsDead = true;
            onDied.Invoke();
        }
    }

    public void Heal(float amount)
    {
        if (IsDead || amount <= 0f) return;

        Current = Mathf.Min(maxHealth, Current + amount);
        onHealthChanged.Invoke(Current, maxHealth);
    }

    public void ResetHealth()
    {
        IsDead = false;
        Current = maxHealth;
        onHealthChanged.Invoke(Current, maxHealth);
    }
}
