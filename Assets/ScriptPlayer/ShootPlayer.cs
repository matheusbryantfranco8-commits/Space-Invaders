using UnityEngine;

public class ShootPlayer : MonoBehaviour
{
    public GameObject projectile_;
    public float cooldownTime = .5f;
    EntityStats stats;
    float cooldown;
    Texture2D green;
    Sprite shot;

    void Start()
    {
        stats = GetComponent<EntityStats>();
        // Os PNGs têm a mesma paleta vermelha. Troque os canais uma vez por partida.
        var source = projectile_.GetComponent<SpriteRenderer>().sprite.texture;
        var pixels = source.GetPixels32();
        for (int i = 0; i < pixels.Length; i++)
        {
            var p = pixels[i];
            pixels[i] = new Color32(p.g, p.r, p.b, p.a);
        }
        green = new Texture2D(source.width, source.height, TextureFormat.RGBA32, false);
        green.filterMode = FilterMode.Point;
        green.wrapMode = TextureWrapMode.Clamp;
        green.SetPixels32(pixels);
        green.Apply(false, true);
        shot = Sprite.Create(green, new Rect(0, 0, green.width, green.height),
            new Vector2(.5f, .5f), projectile_.GetComponent<SpriteRenderer>().sprite.pixelsPerUnit,
            0, SpriteMeshType.FullRect);
    }

    void Update()
    {
        if (!RoundFlow.Running) return;
        cooldown -= Time.deltaTime;
        if (Input.GetKeyDown(KeyCode.Space) && cooldown <= 0)
        {
            Shoot();
            cooldown = cooldownTime;
        }
    }

    void OnDestroy()
    {
        if (shot) Destroy(shot);
        if (green) Destroy(green);
    }

    public void Shoot()
    {
        var projectile = Instantiate(projectile_, transform.position, Quaternion.identity);
        projectile.GetComponent<SpriteRenderer>().sprite = shot;
        if (TryGetComponent<ShipAnimation>(out var art)) art.Fire();
        projectile.GetComponent<Rigidbody2D>().AddForce(Vector2.up * stats.attack_speed, ForceMode2D.Impulse);
        Destroy(projectile, 2f);
    }
}
