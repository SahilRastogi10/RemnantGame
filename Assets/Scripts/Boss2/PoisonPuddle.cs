using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class PoisonPuddle : MonoBehaviour
{
    public float lifetime = 3f;
    public float tickInterval = 0.5f;
    public float tickDamage = 5f;
    public LayerMask targetMask;

    private void OnEnable()
    {
        // 保證 Trigger
        var col = GetComponent<Collider>();
        col.isTrigger = true;
        StartCoroutine(LifeRoutine());
    }

    private IEnumerator LifeRoutine()
    {
        float t = 0f;
        float tickTimer = 0f;
        while (t < lifetime)
        {
            t += Time.deltaTime;
            tickTimer += Time.deltaTime;
            if (tickTimer >= tickInterval)
            {
                tickTimer = 0f;
                DoTickDamage();
            }
            yield return null;
        }
        Destroy(gameObject);
    }

    private void DoTickDamage()
    {
        float radius = 1.2f;
        Collider[] hits = Physics.OverlapSphere(transform.position, radius, targetMask);
        foreach (var h in hits)
        {
            Debug.Log("hit");
            var dmg = h.GetComponentInParent<PlayerHealth>();
            if (dmg != null)
            {
                dmg.TakeDamage(Mathf.RoundToInt(tickDamage));
            }
        }
    }
}