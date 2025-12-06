using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private float startingHealth = 3f;
    public float currentHealth { get; private set; }
    private bool dead;

    private void Awake()
    {
        currentHealth = startingHealth;
    }

    public void TakeDamage(float _damage)
    {
        // Reduce health and clamp it between 0 and max
        currentHealth = Mathf.Clamp(currentHealth - _damage, 0, startingHealth);

        // If still alive, you could play a sound or effect here later
        if (currentHealth > 0)
        {
            Debug.Log($"{gameObject.name} took damage. Current health: {currentHealth}");
        }
        else
        {
            if (!dead)
            {
                Debug.Log($"{gameObject.name} died.");
                GetComponent<PlayerMove>().enabled = false;
                dead = true;
            }
        }
    }

    public void AddHealth(float _value)
    {
        currentHealth = Mathf.Clamp(currentHealth + _value, 0, startingHealth);
        Debug.Log($"{gameObject.name} healed. Current health: {currentHealth}");
    }
}
