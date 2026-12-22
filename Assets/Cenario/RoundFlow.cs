using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class RoundFlow : MonoBehaviour
{
    [SerializeField] Texture2D won, lost;
    [SerializeField] Text phaseLabel;
    [SerializeField] float nextDelay = 3f;
    enum State { Menu, Combat, Paused, Victory, Defeat, Loading }
    State state;
    static RoundFlow active;
    // O próximo carregamento recria escudos, formação e projéteis do zero.
    static int pendingStage, pendingScore;
    static float pendingLives;
    int stage, remaining;
    float shownAt;
    EntityStats stats;
    RectTransform root;
    PixelLabel countdown;

    public static bool Running => active != null && active.state == State.Combat;
    public static bool Resume => pendingStage > 0;
    public static float Difficulty { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetSession()
    {
        active = null;
        pendingStage = pendingScore = 0;
        pendingLives = 0;
        Difficulty = 0;
    }

    void Awake()
    {
        active = this;
        Time.timeScale = 1;
    }

    public void Begin(GameObject formation)
    {
        stage = Mathf.Max(1, pendingStage);
        stats = GameObject.FindWithTag("EntityStats").GetComponent<EntityStats>();
        if (stage > 1) stats.hp = pendingLives;
        FindAnyObjectByType<Pontuacao>().Initialize(pendingScore);
        pendingStage = pendingScore = 0;
        phaseLabel.text = "FASE " + stage.ToString("D2");
        // Aproxima-se de um limite para manter as fases avançadas jogáveis.
        Difficulty = 1f - Mathf.Pow(.88f, stage - 1);
        formation.GetComponent<EnemyMOve>().speed *= 1f + Difficulty;
        stats.enemy_attack_speed *= 1f + .35f * Difficulty;
        var grid = formation.GetComponent<EnemyPrefab>();
        remaining = grid.linhas * grid.colunas;
        state = State.Combat;
    }

    public static void DefeatedEnemy()
    {
        if (Running && --active.remaining == 0) active.End(true);
    }

    public static void GameOver()
    {
        if (Running) active.End(false);
    }

    void CreateOverlay(string name, float opacity)
    {
        var canvas = new GameObject(name, typeof(RectTransform), typeof(Canvas),
            typeof(CanvasScaler), typeof(GraphicRaycaster)).GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 110;
        var scale = canvas.GetComponent<CanvasScaler>();
        scale.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scale.referenceResolution = new Vector2(960, 540);
        scale.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        root = (RectTransform)canvas.transform;
        var shade = Box("Fundo", 0, 0, 0);
        shade.anchorMin = Vector2.zero;
        shade.anchorMax = Vector2.one;
        shade.gameObject.AddComponent<Image>().color = new Color(0, 0, 0, opacity);
    }

    void PauseGame()
    {
        state = State.Paused;
        Time.timeScale = 0;
        CreateOverlay("Pausa", .82f);
        Label("FASE " + stage.ToString("D2"), 130, 20, Color.white);
        Label("PAUSA", 54, 49, new Color32(255,92,88,255));
        var face = Box("Continuar", -49, 322, 60).gameObject.AddComponent<Image>();
        face.color = Color.white;
        var button = face.gameObject.AddComponent<Button>();
        button.targetGraphic = face;
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        button.onClick.AddListener(ContinueGame);
        Label("CONTINUAR", -49, 21, Color.black);
        Label("ESC PARA RETOMAR", -133, 14, Color.white);
    }

    void ContinueGame()
    {
        if (state != State.Paused) return;
        root.gameObject.SetActive(false);
        Destroy(root.gameObject);
        root = null;
        Time.timeScale = 1;
        state = State.Combat;
    }

    void End(bool victory)
    {
        state = victory ? State.Victory : State.Defeat;
        Time.timeScale = 0;
        shownAt = Time.unscaledTime;
        PlayerPrefs.Save();
        CreateOverlay("Resultado", .94f);
        Color accent = victory ? new Color32(102,255,154,255) : new Color32(255,92,88,255);
        Label(victory ? "FASE " + stage.ToString("D2") + " CONCLUÍDA!" : "GAME OVER", 192, 27, accent);
        // Recorta só o título da arte. A instrução original não serve para a próxima fase.
        var banner = Box("Resultado da fase", 107, 510, 102).gameObject.AddComponent<RawImage>();
        banner.texture = victory ? won : lost;
        banner.uvRect = new Rect(230f/960, 308f/720, 500f/960, 100f/720);
        banner.raycastTarget = false;
        Label("PONTOS  " + Pontuacao.instance.Score.ToString("D4"), 16, 22, Color.white);
        Label("RECORDE  " + Pontuacao.instance.Best.ToString("D4"), -32, 16, Color.gray);
        var face = Box("Continuar", -121, 438, 62).gameObject.AddComponent<Image>();
        face.color = accent;
        var button = face.gameObject.AddComponent<Button>();
        button.targetGraphic = face;
        button.onClick.AddListener(Advance);
        Label(victory ? "INICIAR FASE " + (stage + 1) : "JOGAR DE NOVO", -121, 20, Color.black);
        countdown = Label("", -204, 14, Color.white);
        SetHint();
    }

    RectTransform Box(string label, int y, int w, int h)
    {
        var rect = new GameObject(label, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(root, false);
        rect.anchoredPosition = Vector2.up * y;
        rect.sizeDelta = new Vector2(w,h);
        return rect;
    }

    PixelLabel Label(string text, int y, int height, Color color)
    {
        var rect = Box("Legenda",y,880,height);
        rect.gameObject.AddComponent<CanvasRenderer>();
        var label = rect.gameObject.AddComponent<PixelLabel>();
        label.raycastTarget = false;
        label.color = color;
        label.Set(text);
        return label;
    }

    void SetHint()
    {
        int seconds = Mathf.Max(0, Mathf.CeilToInt(nextDelay - (Time.unscaledTime - shownAt)));
        countdown.Set(state == State.Victory ? "PRÓXIMA FASE EM " + seconds + " S" :
            "FASE " + stage.ToString("D2") + "   ESPAÇO OU ENTER PARA REINICIAR");
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (state == State.Combat) { PauseGame(); return; }
            if (state == State.Paused) { ContinueGame(); return; }
        }
        if (state != State.Victory && state != State.Defeat) return;
        SetHint();
        if ((state == State.Victory && Time.unscaledTime - shownAt >= nextDelay) ||
            Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) ||
            Input.GetKeyDown(KeyCode.Space)) Advance();
    }

    void Advance()
    {
        if (Time.unscaledTime - shownAt < .35f || (state != State.Victory && state != State.Defeat)) return;
        bool wonRound = state == State.Victory;
        pendingStage = wonRound ? stage + 1 : 1;
        pendingLives = wonRound ? stats.hp : 0;
        pendingScore = wonRound ? Pontuacao.instance.Score : 0;
        state = State.Loading;
        Time.timeScale = 1;
        SceneManager.LoadScene("SpaceInvaders");
    }

    void OnDestroy()
    {
        if (active == this) { active = null; Time.timeScale = 1; }
    }
}
