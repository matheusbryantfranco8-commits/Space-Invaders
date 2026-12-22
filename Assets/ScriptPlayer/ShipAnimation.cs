using UnityEngine;

// A física e a origem dos tiros permanecem no objeto pai.
public sealed class ShipAnimation : MonoBehaviour
{
    Transform art;
    SpriteRenderer display;
    EntityStats stats;
    float tilt, recoil, flash, lastHealth;

    void Start()
    {
        var original = GetComponent<SpriteRenderer>();
        display = new GameObject("Nave animada").AddComponent<SpriteRenderer>();
        art = display.transform;
        art.SetParent(transform, false);
        display.sprite = original.sprite;
        display.sharedMaterial = original.sharedMaterial;
        display.sortingLayerID = original.sortingLayerID;
        display.sortingOrder = original.sortingOrder + 1;
        original.enabled = false;
        stats = GameObject.FindGameObjectWithTag("EntityStats").GetComponent<EntityStats>();
        lastHealth = stats.hp;
    }

    public void Fire() => recoil = 1;

    void LateUpdate()
    {
        if (!RoundFlow.Running) return;
        if (stats.hp < lastHealth) flash = .28f;
        lastHealth = stats.hp;
        float axis = Input.GetAxis("Horizontal");
        tilt = Mathf.MoveTowards(tilt, -axis * 13, 135 * Time.deltaTime);
        art.localRotation = Quaternion.Euler(0, 0, tilt);
        float hover = .045f * Mathf.Sin(Time.time * 4) * (1 - Mathf.Abs(axis));
        art.localPosition = Vector3.up * (hover - .12f * recoil);
        art.localScale = new Vector3(1 + .065f * recoil, 1 - .085f * recoil, 1);
        display.color = flash > 0 && Mathf.Repeat(flash, .14f) < .07f
            ? new Color(1, .22f, .22f, .68f) : Color.white;
        recoil = Mathf.Max(0, recoil - Time.deltaTime * 6);
        flash = Mathf.Max(0, flash - Time.deltaTime);
    }
}
