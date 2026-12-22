using UnityEngine;

public class CenarioHP : MonoBehaviour
{
    float hp, maximum;
    Texture2D pixels;
    Sprite armor;
    SpriteRenderer view;
    const int W = 32, H = 12;
    static readonly Vector2Int[] Craters = {
        new Vector2Int(9,10), new Vector2Int(24,8),
        new Vector2Int(16,6), new Vector2Int(4,4)
    };

    void Start()
    {
        // O objeto pai Cenario também contém este script, mas não representa um escudo.
        if (!TryGetComponent(out view)) return;
        maximum = hp = GameObject.FindWithTag("EntityStats").GetComponent<EntityStats>().cenariohp;
        pixels = new Texture2D(W,H,TextureFormat.RGBA32,false);
        pixels.filterMode = FilterMode.Point;
        pixels.wrapMode = TextureWrapMode.Clamp;
        Paint(0);
        armor = Sprite.Create(pixels,new Rect(0,0,W,H),Vector2.one*.5f,W,0,SpriteMeshType.FullRect);
        var visual = new GameObject("Blindagem").AddComponent<SpriteRenderer>();
        visual.transform.SetParent(transform,false);
        visual.transform.localScale = new Vector3(1f,(float)W/H,1f);
        visual.sharedMaterial = view.sharedMaterial;
        visual.sortingOrder = view.sortingOrder;
        visual.sprite = armor;
        view.enabled = false;
    }

    void Paint(int damage)
    {
        for (int y=0; y<H; y++)
        for (int x=0; x<W; x++)
        {
            int edge = Mathf.Min(x,W-1-x);
            int cap = Mathf.Max(0,y-7);
            Color32 c = new Color32(43,190,82,255);
            if (y>=9) c = new Color32(119,244,103,255);
            if (y==11 || edge==cap) c = new Color32(186,255,144,255);
            if (y<=1 || edge==0) c = new Color32(16,91,63,255);
            if (y==7 || (y<7 && edge==7)) c = new Color32(24,132,73,255);
            if (y==5 && edge>=10 && edge%3!=0) c = new Color32(10,65,54,255);
            if (edge<cap || (edge>=12 && y<2)) c = new Color32(0,0,0,0);
            for (int i=0; i<damage && c.a>0; i++)
            {
                int d = Mathf.Abs(x-Craters[i].x)+Mathf.Abs(y-Craters[i].y);
                if (d<=2) c = new Color32(0,0,0,0);
                else if (d==3) c = new Color32(10,65,54,255);
            }
            pixels.SetPixel(x,y,c);
        }
        pixels.Apply(false);
    }

    public void TakeDamage(float damage)
    {
        if (!view || hp <= 0) return;
        hp -= damage;
        if (hp <= 0) Destroy(gameObject);
        else Paint(Mathf.Clamp(Mathf.RoundToInt((1-hp/maximum)*5),0,4));
    }

    void OnDestroy()
    {
        if (armor) Destroy(armor);
        if (pixels) Destroy(pixels);
    }
}
