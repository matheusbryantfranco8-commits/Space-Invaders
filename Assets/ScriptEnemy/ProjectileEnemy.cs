using UnityEngine;

public class ProjectileEnemy : MonoBehaviour
{
    public GameObject projectileenemy;
    EntityStats entityStats;
    public float cooldowntime = 2f;   
public float shootchance = 0.3f;  
float cooldown;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        entityStats = GameObject.FindGameObjectWithTag("EntityStats").GetComponent<EntityStats>();
         cooldowntime *= 1f - .25f * RoundFlow.Difficulty;
         shootchance = Mathf.Clamp01(shootchance + .10f * RoundFlow.Difficulty);
         cooldown = Random.Range(0f, cooldowntime);
    }

    // Update is called once per frame
    void Update()
    {
        

        if (RoundFlow.Running) ChanceShootEnemy();
    }


   

   public void ChanceShootEnemy()
{
    cooldown += Time.deltaTime;
    if (cooldown < cooldowntime) return;

    cooldown = 0f; 

    if (Random.Range(0f, 1f) <= shootchance)
    {
        ShootEnemy();
    }
 }


    public void ShootEnemy()
    {
        GameObject projectile = Instantiate(projectileenemy, transform.position, Quaternion.identity);
        Rigidbody2D rb = projectile.GetComponent<Rigidbody2D>();
        rb.AddForce(Vector2.down * entityStats.enemy_attack_speed, ForceMode2D.Impulse);
        Destroy(projectile, 4f);
        }
}
