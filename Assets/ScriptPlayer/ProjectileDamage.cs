using UnityEngine;

public class ProjectileDamage : MonoBehaviour
{
    EntityStats stats;
    bool spent;
    void Awake() => stats = GameObject.FindWithTag("EntityStats").GetComponent<EntityStats>();

    void OnTriggerEnter2D(Collider2D other)
    {
        if (spent || !RoundFlow.Running) return;
        if (other.CompareTag("Enemy"))
        {
            if (other.TryGetComponent<EnemyHP>(out var target)) target.TakeDamage(stats.attack_damage);
        }
        else if (!other.CompareTag("Cenario")) return;
        spent = true;
        Destroy(gameObject);
    }
}
