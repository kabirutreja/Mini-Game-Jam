
using UnityEngine;

public class Rope : MonoBehaviour
{
    [Header("End Points")]
    public GameObject lock1;
    public GameObject lock2;

    [Header("Rope Settings")]
    public int segmentCount = 50;
    [Tooltip("Used only when Auto Length is off")]
    public float segmentLength = 0.225f;
    [Tooltip("Set the rope length from the starting distance between the points")]
    public bool autoLength = true;
    [Tooltip("1 = straight, 1.2 = 20% longer than the gap, so it sags")]
    [Min(1f)] public float slack = 1.2f;
    public Vector2 gravity = new Vector2(0f, -2f);
    [SerializeField, Range(0f, 1f)] private float dampingFactor = 0.98f;
    [SerializeField] private int constraintIterations = 50;

    [Header("Collision")]
    [SerializeField] private LayerMask ropeLayerMask;
    [SerializeField] private float collisionRadius = 0.1f;
    [SerializeField, Range(0f, 1f)] private float bounceFactor = 0.1f;
    [SerializeField] private float correctionClamp = 0.1f;
    [SerializeField] private int collisionSegmentsInterval = 2;
    [Header("Stretch Color")]
    [SerializeField] private Color relaxedColor = Color.green;
    [SerializeField] private Color stretchedColor = Color.red;
    [SerializeField] private Color midColor = Color.yellow;
    [SerializeField] private float stretchStart = 1.02f;
    [SerializeField] private float stretchMax = 1.5f;
    [SerializeField] private float colorSpeed = 0f;
    public float Stretch { get; private set; } = 1f;
    public float Tension => Mathf.InverseLerp(stretchStart, stretchMax, Stretch);
    private float colorTension;
    [SerializeField] private float relaxedGlow = 1.5f;
[SerializeField] private float stretchedGlow = 5f;
[Header("Wiggle")]
    [SerializeField] private float calmWiggle = 0.03f;
    [SerializeField] private float stretchedWiggle = 0.15f;
    [SerializeField] private float waveCount = 3f;
    [SerializeField] private float calmWiggleSpeed = 2f;
    [SerializeField] private float stretchedWiggleSpeed = 10f;
    [Header("Shake")]
    [SerializeField, Range(0f, 1f)] private float shakeStart = 0.75f;
    [SerializeField] private float shakeAmount = 0.08f;
    [SerializeField] private float shakeSpeed = 25f;
    [Header("Sparkles")]
    public ParticleSystem sparks;
     [SerializeField] private ParticleSystem burst;
    [SerializeField, Range(0f, 1f)] private float sparkStart = 0.3f;
    
    private float wavePhase;
    [Header("Hit Flash")]
    public Color flashColor = Color.white;
    public float flashGlow = 8f;
    public float flashDuration = 0.25f;
    private float flashTimer;
    public bool IsVisible => !isHidden;

    private RopeSegment[] segments;
    private Vector3[] drawPositions;
    private LineRenderer lineRenderer;
    private ContactFilter2D filter;
    private readonly Collider2D[] hits = new Collider2D[16];
    private float restLength;
    [SerializeField] private float hideDistance = 10f;
    [SerializeField] private float showDistance = 9.5f;
    public bool isHidden;
    public void Flash()
    {
        flashTimer = flashDuration;
    }
    public Vector2 ClosestPoint(Vector2 point)
    {
        float best = float.MaxValue;
        Vector2 bestPoint = point;
        for (int i = 0; i < segments.Length - 1; i++)
        {
            Vector2 a = segments[i].posNow;
            Vector2 ab = segments[i + 1].posNow - a;
            float t = ab.sqrMagnitude > 0f ? Mathf.Clamp01(Vector2.Dot(point - a, ab) / ab.sqrMagnitude) : 0f;
            Vector2 p = a + ab * t;
            float d = Vector2.Distance(point, p);
            if (d < best) 
            {
                best = d; bestPoint = p; 
            }
        }
    return bestPoint;
    }

    public float DistanceTo(Vector2 point)
    {
        return Vector2.Distance(point, ClosestPoint(point));
    }

    private void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
        

        segmentCount = Mathf.Max(2, segmentCount);
        segments = new RopeSegment[segmentCount];
        drawPositions = new Vector3[segmentCount];

        Vector2 a = lock1.transform.position;
        Vector2 b = lock2.transform.position;
        for (int i = 0; i < segmentCount; i++)
            segments[i] = new RopeSegment(Vector2.Lerp(a, b, i / (float)(segmentCount - 1)));

        restLength = autoLength ? Vector2.Distance(a, b) * slack / (segmentCount - 1): segmentLength;

        lineRenderer.useWorldSpace = true;
        lineRenderer.positionCount = segmentCount;
        //CreateSparks();
    }
    private void Start()
{
    sparks.Stop();
    burst.Stop();
    float distance = Vector2.Distance(lock1.transform.position, lock2.transform.position);
    //it's false at start
    isHidden = distance > hideDistance;
    lineRenderer.enabled = !isHidden;
}

private void UpdateVisibility()
{
    float distance = Vector2.Distance(lock1.transform.position, lock2.transform.position);

    if (!isHidden && distance > hideDistance)
    {
        isHidden = true;
        lineRenderer.enabled = false;
        colorTension = 0f;

        sparks.Stop();
        
            burst.Stop();
            burst.transform.position = drawPositions[segments.Length / 2];
            burst.Play();
        
    }
    else if (isHidden && distance < showDistance)
    {
        isHidden = false;
        lineRenderer.enabled = true;
    }
}
    private void ApplyWiggle()
    {
        float t = colorTension;
        wavePhase += Mathf.Lerp(calmWiggleSpeed, stretchedWiggleSpeed, t) * Time.deltaTime;

        float amplitude = Mathf.Lerp(calmWiggle, stretchedWiggle, t);
        float shake = Mathf.InverseLerp(shakeStart, 1f, t) * shakeAmount;

        int last = segments.Length - 1;
        for (int i = 1; i < last; i++)
        {
            Vector2 tangent = (segments[i + 1].posNow - segments[i - 1].posNow).normalized;
            Vector2 normal = new Vector2(-tangent.y, tangent.x);

            float u = i / (float)last;
            float envelope = Mathf.Sin(u * Mathf.PI); 
            float wave = Mathf.Sin(u * waveCount * 2f * Mathf.PI - wavePhase) * amplitude;
            float jitter = (Mathf.PerlinNoise(u * 8f, Time.time * shakeSpeed) - 0.5f) * 2f * shake;

            drawPositions[i] += (Vector3)(normal * ((wave + jitter) * envelope));
        }
    }

    private void UpdateSparks()
    { 

        sparks.transform.position = drawPositions[segments.Length / 2];

    bool shouldPlay = !isHidden && colorTension >= sparkStart;
    if (shouldPlay && !sparks.isEmitting)
            {
            sparks.Play();
            }
    else if (!shouldPlay && sparks.isEmitting)
        {
            sparks.Stop();
        }
    }

    private void FixedUpdate()
    {
        filter = new ContactFilter2D { useTriggers = false };
        filter.SetLayerMask(ropeLayerMask);

        Simulate();
        PinEnds();

        int interval = Mathf.Max(1, collisionSegmentsInterval);
        for (int i = 0; i < constraintIterations; i++)
        {
            ApplyConstraints();
            if (i % interval == 0 || i == constraintIterations - 1)
                HandleCollisions();
        }
        UpdateStretch();
    }
    private void UpdateStretch()
    {
        float length = 0f;
        for (int i = 0; i < segments.Length - 1; i++)
            length += Vector2.Distance(segments[i].posNow, segments[i + 1].posNow);

        float restTotal = restLength * (segments.Length - 1);
        Stretch = restTotal > 0.00001f ? length / restTotal : 1f;
    }

    private void UpdateColor()
    {
        colorTension = Mathf.Lerp(colorTension, Tension, 1f - Mathf.Exp(-colorSpeed * Time.deltaTime));
        Color color = colorTension < 0.5f? Color.Lerp(relaxedColor, midColor, colorTension * 2f) : Color.Lerp(midColor, stretchedColor, (colorTension - 0.5f) * 2f);

        lineRenderer.startColor = Color.white;
        lineRenderer.endColor = Color.white;

        float glow = Mathf.Lerp(relaxedGlow, stretchedGlow, colorTension);
        Color glowColor = color * glow;
        if (flashTimer>0f)
        {
            glowColor = Color.Lerp(glowColor, flashColor*flashGlow,flashTimer/flashDuration);
            flashTimer -= Time.deltaTime;
        }
        glowColor.a = color.a;
        lineRenderer.material.color = glowColor;
    }

    private void LateUpdate()
    {
        UpdateVisibility();
        if (isHidden)
        {
            return;
        }
        float z = lock1.transform.position.z;
        for (int i = 0; i < segments.Length; i++)
            drawPositions[i] = new Vector3(segments[i].posNow.x, segments[i].posNow.y, z);

        
        drawPositions[0] = lock1.transform.position;
        drawPositions[segments.Length - 1] = lock2.transform.position;
        
        UpdateColor();
        ApplyWiggle();
        lineRenderer.SetPositions(drawPositions);
        //Vector3 middle = drawPositions[segments.Length / 2];
        //sparks.transform.position = middle;
        //burst.transform.position = middle;
        UpdateSparks();
    }

    private void PinEnds()
    {
        segments[0] = new RopeSegment(lock1.transform.position);
        segments[segments.Length - 1] = new RopeSegment(lock2.transform.position);
    }

    private void Simulate()
    {
        for (int i = 1; i < segments.Length - 1; i++)
        {
            Vector2 velocity = (segments[i].posNow - segments[i].posOld) * dampingFactor;
            segments[i].posOld = segments[i].posNow;
            segments[i].posNow += velocity + gravity * Time.fixedDeltaTime;
        }
    }

    private void ApplyConstraints()
    {
        int last = segments.Length - 1;
        for (int i = 0; i < last; i++)
        {
            float weightA = i == 0 ? 0f : 1f;
            float weightB = i + 1 == last ? 0f : 1f;
            float total = weightA + weightB;
            if (total == 0f) continue;

            Vector2 delta = segments[i + 1].posNow - segments[i].posNow;
            float distance = delta.magnitude;
            if (distance < 0.00001f) continue;
            Vector2 correction = delta * ((distance - restLength) / distance);
            segments[i].posNow += correction * (weightA / total);
            segments[i + 1].posNow -= correction * (weightB / total);
        }
    }

    private void HandleCollisions()
    {
        for (int i = 1; i < segments.Length - 1; i++)
        {
            RopeSegment segment = segments[i];
            int count = Physics2D.OverlapCircle(segment.posNow, collisionRadius, filter, hits);

            for (int j = 0; j < count; j++)
            {
                Collider2D col = hits[j];
                Vector2 closest = col.ClosestPoint(segment.posNow);
                Vector2 offset = segment.posNow - closest;
                float distance = offset.magnitude;
                if (distance >= collisionRadius) continue;

                Vector2 normal;
                float penetration;
                if (distance > 0.00001f)
                {
                    normal = offset / distance;
                    penetration = collisionRadius - distance;
                }
                else
                {
                    // Point is inside the collider: push away from its center
                    normal = (segment.posNow - (Vector2)col.bounds.center).normalized;
                    if (normal == Vector2.zero) normal = Vector2.up;
                    penetration = collisionRadius;
                }

                Vector2 velocity = segment.posNow - segment.posOld;
                segment.posNow += normal * Mathf.Min(penetration, correctionClamp);

                // Only bounce if moving into the surface
                if (Vector2.Dot(velocity, normal) < 0f)
                    velocity = Vector2.Reflect(velocity, normal) * bounceFactor;

                segment.posOld = segment.posNow - velocity;
            }

            segments[i] = segment;
        }
    }

    public struct RopeSegment
    {
        public Vector2 posNow;
        public Vector2 posOld;

        public RopeSegment(Vector2 pos)
        {
            posNow = pos;
            posOld = pos;
        }
    }
}