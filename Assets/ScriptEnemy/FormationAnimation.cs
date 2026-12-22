using UnityEngine;

// As três fileiras compartilham os dois quadros e mantêm as cores dos prefabs.
public sealed class FormationAnimation : MonoBehaviour
{
    [SerializeField] Texture2D sheet;
    [SerializeField, Min(.05f)] float secondsPerFrame = .32f;
    Texture2D neutral;
    Sprite first, second;
    int previous = -1;

    void Start()
    {
        neutral = new Texture2D(sheet.width, sheet.height, TextureFormat.RGBA32, false);
        neutral.filterMode = FilterMode.Point;
        neutral.wrapMode = TextureWrapMode.Clamp;
        var pixels = sheet.GetPixels32();
        for (int i = 0; i < pixels.Length; i++)
        {
            var p = pixels[i];
            byte level = (byte)((2 * p.r + p.g) / 3);
            pixels[i] = new Color32(level, level, level, p.a);
        }
        neutral.SetPixels32(pixels);
        neutral.Apply(false, true);
        first = Frame(0, 13);
        second = Frame(30, 14);
    }

    Sprite Frame(int x, int width)
    {
        return Sprite.Create(neutral, new Rect(x, 0, width, 14), new Vector2(.5f, .5f),
            14, 0, SpriteMeshType.FullRect);
    }

    void LateUpdate()
    {
        int frame = Mathf.FloorToInt(Time.time / secondsPerFrame) % 2;
        if (frame == previous) return;
        previous = frame;
        foreach (Transform enemy in transform)
        {
            if (enemy.TryGetComponent<SpriteRenderer>(out var image))
                image.sprite = frame == 0 ? first : second;
        }
    }

    void OnDestroy()
    {
        if (first) Destroy(first);
        if (second) Destroy(second);
        if (neutral) Destroy(neutral);
    }
}
