using UnityEngine;
using UnityEngine.UI;
using TMPro;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(EnemyHealth))]
public class EnemyBoss : MonoBehaviour
{
    [Header("General")]
    public string bossName = "The Warden";
    public EnemyProjectile projectilePrefab;
    public float engageRange = 14f;
    public float moveSpeed = 1.6f;
    public float preferredDistance = 3.5f;
    public float spawnOffset = 1.2f;

    [Header("Phases (fraction of max health)")]
    [Range(0f, 1f)] public float phase2At = 0.6f;
    [Range(0f, 1f)] public float phase3At = 0.3f;

    [Header("Aimed shots (all phases)")]
    public float aimedCooldown = 2.2f;
    public float aimedSpread = 6f;

    [Header("Ring (phase 2+)")]
    public float ringCooldown = 5f;
    public int ringCount = 12;

    [Header("Dash (phase 3)")]
    public float dashCooldown = 6f;
    public float dashWindup = 0.9f;
    public float dashSpeed = 10f;
    public float dashDuration = 0.45f;
    public float dashRecover = 1.2f;
    public float dashHitRadius = 1.6f;
    public int dashDamage = 2;
    public Color warningColor = new Color(1f, 0.5f, 0.1f);

    [Header("Sounds")]
    public AudioClip shootClip;
    public AudioClip ringClip;
    public AudioClip windupClip;
    public AudioClip phaseClip;
    [Range(0f, 1f)] public float volume = 0.8f;

    private enum Mode { Move, Windup, Dash, Recover }

    private Mode mode = Mode.Move;
    private float modeEnd;
    private Vector2 dashDir;
    private bool dashHit;

    private int phase = 1;
    private bool engaged;
    private bool dead;
    private float nextAimed, nextRing, nextDash;
    private float ringOffset;

    private Rigidbody2D rb;
    private EnemyHealth health;
    private Transform player;
    private SpriteRenderer[] renderers;
    private Color[] originalColors;

    private GameObject barCanvas;
    private RectTransform barFill;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;

        health = GetComponent<EnemyHealth>();
        health.Died += OnDied;

        renderers = GetComponentsInChildren<SpriteRenderer>();
        originalColors = new Color[renderers.Length];
        for (int i = 0; i < renderers.Length; i++)
            originalColors[i] = renderers[i].color;

        BuildBar();
    }

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
        else Debug.LogWarning("Boss: no object tagged Player found", gameObject);

        if (projectilePrefab == null)
            Debug.LogWarning("Boss: Projectile Prefab slot is empty", gameObject);
    }

    void OnDestroy()
    {
        if (health != null) health.Died -= OnDied;
        if (barCanvas != null) Destroy(barCanvas);
    }

    void Update()
    {
        if (dead || player == null) return;

        if (!engaged)
        {
            if (Vector2.Distance(player.position, transform.position) <= engageRange)
                Engage();
            return;
        }

        UpdatePhaseAndBar();

        switch (mode)
        {
            case Mode.Move:
                HandleMove();
                HandleAttacks();
                break;

            case Mode.Windup:
                rb.linearVelocity = Vector2.zero;
                if (Time.time >= modeEnd) StartDash();
                break;

            case Mode.Dash:
                rb.linearVelocity = dashDir * dashSpeed;

                if (!dashHit && Vector2.Distance(player.position, transform.position) <= dashHitRadius)
                {
                    dashHit = true;
                    player.SendMessageUpwards("TakeDamage", dashDamage, SendMessageOptions.DontRequireReceiver);
                }

                if (Time.time >= modeEnd) StartRecover();
                break;

            case Mode.Recover:
                rb.linearVelocity = Vector2.zero;
                if (Time.time >= modeEnd) mode = Mode.Move;
                break;
        }
    }

    void Engage()
    {
        engaged = true;
        barCanvas.SetActive(true);
        nextAimed = Time.time + 1.5f;
        nextRing = Time.time + 3f;
        nextDash = Time.time + 4f;
    }

    void UpdatePhaseAndBar()
    {
        float f = (float)health.CurrentHealth / Mathf.Max(1, health.MaxHealth);
        barFill.anchorMax = new Vector2(Mathf.Clamp01(f), 1f);

        int p = f <= phase3At ? 3 : (f <= phase2At ? 2 : 1);
        if (p > phase)
        {
            phase = p;
            PlaySound(phaseClip);
            nextRing = Time.time + 1.5f;
            nextDash = Time.time + 2.5f;
        }
    }

    void HandleMove()
    {
        Vector2 to = (Vector2)player.position - (Vector2)transform.position;
        float dist = to.magnitude;
        Vector2 dir = dist > 0.001f ? to / dist : Vector2.right;

        Vector2 vel = Vector2.zero;
        if (dist > preferredDistance + 1f) vel = dir * moveSpeed;

        rb.linearVelocity = vel;
        health.SetMoving(vel.sqrMagnitude > 0.01f);
        health.FaceDirection(to.x);
    }

    void HandleAttacks()
    {
        float m = phase == 3 ? 0.7f : 1f;

        if (Time.time >= nextAimed)
        {
            FireAimed();
            nextAimed = Time.time + aimedCooldown * m;
        }

        if (phase >= 2 && Time.time >= nextRing)
        {
            FireRing();
            nextRing = Time.time + ringCooldown * m;
        }

        if (phase >= 3 && Time.time >= nextDash)
            StartWindup();
    }

    void FireAimed()
    {
        Vector2 to = (Vector2)player.position - (Vector2)transform.position;
        Vector2 dir = Rotate(to.normalized, Random.Range(-aimedSpread, aimedSpread));

        Shoot(dir);
        PlaySound(shootClip);
        health.PlayAnimation(PlayerState.ATTACK, 0);
    }

    void FireRing()
    {
        float step = 360f / Mathf.Max(1, ringCount);

        for (int i = 0; i < ringCount; i++)
            Shoot(Rotate(Vector2.right, ringOffset + i * step));

        ringOffset += step / 2f;   // shift the gaps each time

        PlaySound(ringClip);
        health.PlayAnimation(PlayerState.ATTACK, 0);
    }

    void Shoot(Vector2 dir)
    {
        if (projectilePrefab == null) return;

        Vector3 origin = transform.position + (Vector3)(dir * spawnOffset);
        EnemyProjectile proj = Instantiate(projectilePrefab, origin, Quaternion.identity);
        proj.Launch(dir);
    }

    void StartWindup()
    {
        mode = Mode.Windup;
        modeEnd = Time.time + dashWindup;

        dashDir = ((Vector2)player.position - (Vector2)transform.position).normalized;

        health.SetMoving(false);
        health.FaceDirection(dashDir.x);
        SetTint(true);
        PlaySound(windupClip);
    }

    void StartDash()
    {
        mode = Mode.Dash;
        modeEnd = Time.time + dashDuration;
        dashHit = false;

        SetTint(false);
        health.SetMoving(true);
    }

    void StartRecover()
    {
        mode = Mode.Recover;
        modeEnd = Time.time + dashRecover;
        nextDash = Time.time + dashCooldown;

        rb.linearVelocity = Vector2.zero;
        health.SetMoving(false);
    }

    void OnDied(EnemyHealth h)
    {
        dead = true;
        rb.linearVelocity = Vector2.zero;
        SetTint(false);

        if (barCanvas != null) Destroy(barCanvas);
        Debug.Log("Boss defeated: " + bossName);

        enabled = false;
    }

    void SetTint(bool warning)
    {
        for (int i = 0; i < renderers.Length; i++)
            if (renderers[i] != null)
                renderers[i].color = warning ? warningColor : originalColors[i];
    }

    void PlaySound(AudioClip clip)
    {
        if (clip == null || Camera.main == null) return;
        AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position, volume);
    }

    static Vector2 Rotate(Vector2 v, float degrees)
    {
        float r = degrees * Mathf.Deg2Rad;
        float c = Mathf.Cos(r), s = Mathf.Sin(r);
        return new Vector2(v.x * c - v.y * s, v.x * s + v.y * c);
    }

    // ---------- boss health bar (top centre) ----------

    void BuildBar()
    {
        barCanvas = new GameObject("BossBarCanvas");

        Canvas canvas = barCanvas.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 60;

        CanvasScaler scaler = barCanvas.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);

        GameObject panel = MakeRect("Panel", barCanvas.transform);
        panel.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.6f);
        RectTransform pr = panel.GetComponent<RectTransform>();
        pr.anchorMin = pr.anchorMax = pr.pivot = new Vector2(0.5f, 1f);
        pr.anchoredPosition = new Vector2(0f, -24f);
        pr.sizeDelta = new Vector2(900f, 80f);

        TextMeshProUGUI nameText = MakeText("Name", panel.transform, 32, FontStyles.Bold,
            new Color(1f, 0.85f, 0.5f),
            new Vector2(0f, 0.5f), new Vector2(1f, 1f), new Vector2(16f, 0f), new Vector2(-16f, -4f));
        nameText.text = bossName;
        nameText.alignment = TextAlignmentOptions.Center;

        GameObject bg = MakeRect("BarBackground", panel.transform);
        bg.AddComponent<Image>().color = new Color(1f, 1f, 1f, 0.15f);
        RectTransform br = bg.GetComponent<RectTransform>();
        br.anchorMin = new Vector2(0f, 0.12f);
        br.anchorMax = new Vector2(1f, 0.45f);
        br.offsetMin = new Vector2(16f, 0f);
        br.offsetMax = new Vector2(-16f, 0f);

        GameObject fill = MakeRect("BarFill", bg.transform);
        fill.AddComponent<Image>().color = new Color(0.8f, 0.1f, 0.1f);
        barFill = fill.GetComponent<RectTransform>();
        barFill.anchorMin = Vector2.zero;
        barFill.anchorMax = new Vector2(1f, 1f);
        barFill.offsetMin = Vector2.zero;
        barFill.offsetMax = Vector2.zero;

        barCanvas.SetActive(false);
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