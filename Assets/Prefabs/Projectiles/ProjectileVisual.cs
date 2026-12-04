using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class ProjectileVisual : MonoBehaviour
{
    public Color coreColor = new Color(0.85f, 0.55f, 1f);
    public Color tailColor = new Color(0.45f, 0.1f, 0.85f, 0f);
    public float trailTime = 0.35f;
    public float trailWidth = 0.3f;
    public float pulseSpeed = 12f;
    public float pulseAmount = 0.15f;

    private SpriteRenderer sr;
    private Vector3 baseScale;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        sr.color = coreColor;
        baseScale = transform.localScale;

        TrailRenderer trail = gameObject.AddComponent<TrailRenderer>();
        trail.time = trailTime;
        trail.widthMultiplier = trailWidth;
        trail.widthCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 0f));
        trail.material = new Material(Shader.Find("Sprites/Default"));
        trail.numCapVertices = 4;
        trail.sortingLayerID = sr.sortingLayerID;
        trail.sortingOrder = sr.sortingOrder - 1;

        Gradient g = new Gradient();
        g.SetKeys(
            new[] { new GradientColorKey(coreColor, 0f), new GradientColorKey(tailColor, 1f) },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) });
        trail.colorGradient = g;
    }

    void Update()
    {
        float s = 1f + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;
        transform.localScale = baseScale * s;
    }
}