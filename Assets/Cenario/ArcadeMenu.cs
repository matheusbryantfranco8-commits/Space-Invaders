using UnityEngine;
using UnityEngine.UI;

public sealed class ArcadeMenu : MonoBehaviour
{
    [SerializeField] Texture2D title, play;
    [SerializeField] GameObject ship, formation;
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
        var face = Picture("Play", play, 206, 110, -233);
        button = face.rectTransform;
        var action = face.gameObject.AddComponent<Button>();
        action.targetGraphic = face;
        var colors = action.colors;
        colors.highlightedColor = new Color(1, .52f, .52f);
        colors.pressedColor = new Color(1, .27f, .27f);
        action.colors = colors;
        action.onClick.AddListener(Begin);
        Fit();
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
