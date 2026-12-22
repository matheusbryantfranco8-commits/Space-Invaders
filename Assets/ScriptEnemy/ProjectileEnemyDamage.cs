using UnityEngine;

public class ProjectileEnemyDamage : MonoBehaviour
{
    EntityStats stats;
    bool spent;
    void Awake() => stats = GameObject.FindWithTag("EntityStats").GetComponent<EntityStats>();

    void OnTriggerEnter2D(Collider2D other)
    {
        if (spent || !RoundFlow.Running) return;
        if (other.CompareTag("Player"))
        {
            stats.hp = Mathf.Max(0, stats.hp - stats.enemy_damage);
            if (stats.hp <= 0) RoundFlow.GameOver();
        }
        else if (other.CompareTag("Cenario"))
        {
            if (other.TryGetComponent<CenarioHP>(out var wall)) wall.TakeDamage(stats.enemy_damage);
        }
        else return;
        spent = true;
        Destroy(gameObject);
    }
}
