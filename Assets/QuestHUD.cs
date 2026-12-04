using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class QuestHUD : MonoBehaviour
{
    public enum HudCorner { TopLeft, TopCenter, BottomLeft, BottomCenter, BottomRight }

    public HudCorner corner = HudCorner.BottomLeft;
    public Vector2 margin = new Vector2(20f, 20f);
    public Vector2 panelSize = new Vector2(460f, 120f);
    public Color panelColor = new Color(0f, 0f, 0f, 0.6f);
    public Color barColor = new Color(0.85f, 0.65f, 0.2f);
    public Color completeColor = new Color(0.4f, 0.9f, 0.4f);
    public AudioClip completeClip;
    [Range(0f, 1f)] public float volume = 0.8f;

    private GameObject panel;
    private TextMeshProUGUI titleText;
    private TextMeshProUGUI rewardText;
    private RectTransform fillRect;
    private Image fillImage;
    private QuestManager manager;

    void Awake()
    {
        Build();
    }

    void Start()
    {
        manager = QuestManager.Instance;
        if (manager != null) manager.QuestCompleted += OnQuestCompleted;
    }

    void OnDestroy()
    {
        if (manager != null) manager.QuestCompleted -= OnQuestCompleted;
    }

    void OnQuestCompleted(Quest q)
    {
        if (completeClip != null && Camera.main != null)
            AudioSource.PlayClipAtPoint(completeClip, Camera.main.transform.position, volume);
    }

    void Update()
    {
        QuestManager qm = QuestManager.Instance;
        if (qm == null || qm.Active == null)
        {
            panel.SetActive(false);
            return;
        }

        panel.SetActive(true);
        Quest q = qm.Active;

        float p = q.target > 0 ? Mathf.Clamp01((float)q.progress / q.target) : 1f;

        titleText.text = q.title + "   " + Mathf.Min(q.progress, q.target) + "/" + q.target;
        rewardText.text = q.completed ? "COMPLETE!  " + q.rewardText : q.rewardText;

        fillRect.anchorMax = new Vector2(p, 1f);
        fillImage.color = q.completed ? completeColor : barColor;
    }

    Vector2 AnchorFor(HudCorner c)
    {
        switch (c)
        {
            case HudCorner.TopLeft:      return new Vector2(0f, 1f);
            case HudCorner.TopCenter:    return new Vector2(0.5f, 1f);
            case HudCorner.BottomCenter: return new Vector2(0.5f, 0f);
            case HudCorner.BottomRight:  return new Vector2(1f, 0f);
            default:                     return new Vector2(0f, 0f); // BottomLeft
        }
    }

    void Build()
    {
        GameObject canvasGO = new GameObject("QuestCanvas");
        canvasGO.transform.SetParent(transform, false);

        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 50;

        CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);

   
        panel = MakeRect("Panel", canvasGO.transform);
        panel.AddComponent<Image>().color = panelColor;
        RectTransform pr = panel.GetComponent<RectTransform>();

        Vector2 a = AnchorFor(corner);
        pr.anchorMin = pr.anchorMax = pr.pivot = a;
        float px = a.x < 0.5f ? Mathf.Abs(margin.x) : (a.x > 0.5f ? -Mathf.Abs(margin.x) : 0f);
        float py = a.y > 0.5f ? -Mathf.Abs(margin.y) : Mathf.Abs(margin.y);
        pr.anchoredPosition = new Vector2(px, py);
        pr.sizeDelta = panelSize;

      
        titleText = MakeText("Title", panel.transform, 30, FontStyles.Bold, Color.white,
            new Vector2(0f, 0.6f), new Vector2(1f, 1f), new Vector2(14f, 0f), new Vector2(-14f, -6f));

     
        GameObject barBg = MakeRect("BarBackground", panel.transform);
        barBg.AddComponent<Image>().color = new Color(1f, 1f, 1f, 0.15f);
        RectTransform br = barBg.GetComponent<RectTransform>();
        br.anchorMin = new Vector2(0f, 0.38f);
        br.anchorMax = new Vector2(1f, 0.56f);
        br.offsetMin = new Vector2(14f, 0f);
        br.offsetMax = new Vector2(-14f, 0f);

      
        GameObject fill = MakeRect("BarFill", barBg.transform);
        fillImage = fill.AddComponent<Image>();
        fillImage.color = barColor;
        fillRect = fill.GetComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = new Vector2(0f, 1f);
        fillRect.offsetMin = Vector2.zero;
        fillRect.offsetMax = Vector2.zero;

        
        rewardText = MakeText("Reward", panel.transform, 22, FontStyles.Italic,
            new Color(1f, 0.9f, 0.6f),
            new Vector2(0f, 0f), new Vector2(1f, 0.36f), new Vector2(14f, 4f), new Vector2(-14f, 0f));
    }

    GameObject MakeRect(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go;
    }

    TextMeshProUGUI MakeText(string name, Transform parent, float size, FontStyles style, Color color,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
    {
        GameObject go = MakeRect(name, parent);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.offsetMin = offsetMin;
        rt.offsetMax = offsetMax;

        TextMeshProUGUI t = go.AddComponent<TextMeshProUGUI>();
        t.fontSize = size;
        t.fontStyle = style;
        t.color = color;
        t.alignment = TextAlignmentOptions.MidlineLeft;
        t.raycastTarget = false;
        return t;
    }
}