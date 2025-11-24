using UnityEngine;

[RequireComponent(typeof(Collider))]
public class SafeZoneHeal : MonoBehaviour
{
    [Header("Healing Settings")]
    [Tooltip("Seconds per 1 health point while player stands in the zone.")]
    public float healIntervalSeconds = 10f;  // 10 seconds per 1 HP

    [Tooltip("Health points to add each interval.")]
    public int healAmount = 1;

    private bool playerInside = false;
    private float healTimer = 0f;
    private PlayerHealth playerHealth;

    void Awake()
    {
        var col = GetComponent<Collider>();
        if (col != null)
        {
            col.isTrigger = true;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        playerHealth = other.GetComponent<PlayerHealth>();
        if (playerHealth != null)
        {
            playerInside = true;
            healTimer = 0f; // reset when we enter
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (playerHealth != null && other.gameObject == playerHealth.gameObject)
        {
            playerInside = false;
            playerHealth = null;
        }
    }

    void Update()
    {
        if (!playerInside || playerHealth == null) return;

        // Already at or above max health then do nothing
        if (playerHealth.currentHealth >= playerHealth.maxHealth) return;

        healTimer += Time.deltaTime;

        if (healTimer >= healIntervalSeconds)
        {
            healTimer -= healIntervalSeconds;
            playerHealth.Heal(healAmount);
        }
    }
}
