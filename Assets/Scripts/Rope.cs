using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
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

    private RopeSegment[] segments;
    private Vector3[] drawPositions;
    private LineRenderer lineRenderer;
    private ContactFilter2D filter;
    private readonly Collider2D[] hits = new Collider2D[16];
    private float restLength;

    private void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
        if (lock1 == null || lock2 == null)
        {
            Debug.LogError("Rope: assign both Lock 1 and Lock 2.", this);
            enabled = false;
            return;
        }

        segmentCount = Mathf.Max(2, segmentCount);
        segments = new RopeSegment[segmentCount];
        drawPositions = new Vector3[segmentCount];

        Vector2 a = lock1.transform.position;
        Vector2 b = lock2.transform.position;
        for (int i = 0; i < segmentCount; i++)
            segments[i] = new RopeSegment(Vector2.Lerp(a, b, i / (float)(segmentCount - 1)));

        restLength = autoLength
            ? Vector2.Distance(a, b) * slack / (segmentCount - 1)
            : segmentLength;

        lineRenderer.useWorldSpace = true;
        lineRenderer.positionCount = segmentCount;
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
    }

    private void LateUpdate()
    {
        float z = lock1.transform.position.z;
        for (int i = 0; i < segments.Length; i++)
            drawPositions[i] = new Vector3(segments[i].posNow.x, segments[i].posNow.y, z);

        // Keep the visible ends attached between physics steps
        drawPositions[0] = lock1.transform.position;
        drawPositions[segments.Length - 1] = lock2.transform.position;
        lineRenderer.SetPositions(drawPositions);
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