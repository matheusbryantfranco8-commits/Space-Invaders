using UnityEngine;
using UnityEngine.UI;

public sealed class ArcadeMenu : MonoBehaviour
{
    [SerializeField] Texture2D title, play;
    [SerializeField] GameObject ship, formation;
    [SerializeField] string instagramUser = "";
    Canvas overlay;
    RectTransform button;
    bool started;

    void Start()
    {
        if (RoundFlow.Resume) { Begin(); return; }
        overlay = new GameObject("Abertura", typeof(RectTransform), typeof(Canvas),
            typeof(GraphicRaycaster)).GetComponent<Canvas>();
        overlay.renderMode = RenderMode.ScreenSpaceOverlay;
        overlay.sortingOrder = 100;

        var black = new GameObject("Fundo", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
        black.transform.SetParent(overlay.transform, false);
        black.color = Color.black;
        black.rectTransform.anchorMin = Vector2.zero;
        black.rectTransform.anchorMax = Vector2.one;
        black.rectTransform.sizeDelta = Vector2.zero;

        Picture("Título", title, 956, 712, 0).raycastTarget = false;
        var face = Picture("Play", play, 206, 110, -208);
        button = face.rectTransform;
        var action = face.gameObject.AddComponent<Button>();
        action.targetGraphic = face;
        var colors = action.colors;
        colors.highlightedColor = new Color(1, .52f, .52f);
        colors.pressedColor = new Color(1, .27f, .27f);
        action.colors = colors;
        action.onClick.AddListener(Begin);
        if (!string.IsNullOrWhiteSpace(instagramUser)) InstagramButton();
        Fit();
    }

    void InstagramButton()
    {
        var frame = new GameObject("Instagram", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
        var rect = frame.rectTransform;
        rect.SetParent(overlay.transform, false);
        rect.sizeDelta = new Vector2(290, 60);
        rect.anchoredPosition = Vector2.down * 308;
        frame.color = new Color32(255, 94, 107, 255);
        var inside = new GameObject("Fundo", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
        inside.rectTransform.SetParent(rect, false);
        inside.rectTransform.sizeDelta = rect.sizeDelta - Vector2.one * 6;
        inside.color = new Color32(24, 17, 27, 255);
        inside.raycastTarget = false;
        var caption = new GameObject("Instagram", typeof(RectTransform), typeof(CanvasRenderer),
            typeof(PixelLabel)).GetComponent<PixelLabel>();
        caption.rectTransform.SetParent(rect, false);
        caption.rectTransform.sizeDelta = new Vector2(248, 26);
        caption.raycastTarget = false;
        caption.Set("INSTAGRAM");
        var link = frame.gameObject.AddComponent<Button>();
        link.targetGraphic = frame;
        link.navigation = new Navigation { mode = Navigation.Mode.None };
        link.onClick.AddListener(() => Application.OpenURL("https://www.instagram.com/" +
            instagramUser.Trim().TrimStart('@') + "/"));
    }

    RawImage Picture(string label, Texture2D texture, int w, int h, int y)
    {
        var image = new GameObject(label, typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
        image.transform.SetParent(overlay.transform, false);
        image.texture = texture;
        image.rectTransform.sizeDelta = new Vector2(w, h);
        image.rectTransform.anchoredPosition = Vector2.up * y;
        return image;
    }

    void Fit()
    {
        overlay.scaleFactor = Mathf.Max(.01f, Mathf.Min(Screen.width / 956f, Screen.height / 712f));
    }

    void Update()
    {
        if (started) return;
        Fit();
        button.localScale = Vector3.one * (1 + .025f * Mathf.Sin(4 * Time.unscaledTime));
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)) Begin();
    }

    void Begin()
    {
        if (started) return;
        started = true;
        if (overlay)
        {
            overlay.gameObject.SetActive(false);
            Destroy(overlay.gameObject);
        }
        GetComponent<RoundFlow>().Begin(formation);
        ship.SetActive(true);
        formation.SetActive(true);
        enabled = false;
    }
}
