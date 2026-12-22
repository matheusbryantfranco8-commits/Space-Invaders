using UnityEngine;

public class EnemyHP : MonoBehaviour
{
    float hp;
    void Awake()
    {
        hp = GameObject.FindWithTag("EntityStats").GetComponent<EntityStats>().enemyhp;
    }

    public void TakeDamage(float damage)
    {
        if (!RoundFlow.Running || hp <= 0) return;
        hp -= damage;
        if (hp > 0) return;
        Pontuacao.instance.AddScore(10);
        RoundFlow.DefeatedEnemy();
        Destroy(gameObject);
    }
}
