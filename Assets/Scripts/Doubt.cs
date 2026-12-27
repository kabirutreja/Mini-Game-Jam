
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Doubt : MonoBehaviour
{
    public int maxHealth = 3;
    public float moveSpeed = 1.5f;
    public float playerStunTime  = 1f;
    public float ropeTouchDistance = 0.1f;
    public float pushSpeed = 6f;
    public float pushTime = 0.2f;
    public float stunTime = 1f;
    public float hitCooldown = 1.5f;
    public SpriteRenderer[] sprite;
    public Transform visual;
    public Color lowHealthColor = new Color(1f, 0.45f, 0.45f);
    public float shakeAmount = 0.12f;
    public float shakeTime = 0.25f;
    public Color hitColor = Color.red;
    public ParticleSystem hiteffect;
    public ParticleSystem explosion;
    public AudioClip hitSound;
    public AudioClip deathSound;
    public float hitScreenShake = 0.05f;
    public float finalScreenShake = 0.3f;
    public float finalShakeTime = 0.3f;
    private Transform player1, player2;
    private Rope rope;
    private Rigidbody2D rb;
    private Color normalColor;
    private int health;
    private bool stunned;
    private float nextHitTime;
    private Vector2 pushVelocity;
    public float chaseRange = 6f;
    private Camera mainCam;
    public CombatFeedback fx;
    public finishgame fg;
    private Animator anim;



    
    // Start is called before the first frame update
    public void Init(Transform p1, Transform p2, Rope r)
    {

        player1 = p1;
        player2 = p2;
        rope = r;
    }

    // Update is called once per frame
    private void Awake()
    {
        rope = FindFirstObjectByType<Rope>();
        player1 = GameObject.FindGameObjectWithTag("p1").transform;
        player2 = GameObject.FindGameObjectWithTag("p2").transform;
        rb = GetComponent<Rigidbody2D>();
        health = maxHealth;
        UpdateTint();
        mainCam = Camera.main;
        anim = GetComponent<Animator>();

    }
    private void FixedUpdate()
    {
        if (stunned)
        {
            rb.MovePosition(rb.position + pushVelocity * Time.fixedDeltaTime);
            return;
        }
        Vector3 viewPos = mainCam.WorldToViewportPoint(rb.position);
        bool isOnScreen = viewPos.x >= 0f && viewPos.x <= 1f && viewPos.y >= 0f && viewPos.y <= 1f && viewPos.z > 0f;

        if (isOnScreen)
        {
            Vector2 pos = rb.position;
            Vector2 a = player1.position;
            Vector2 b = player2.position;
         Vector2 target = (a - pos).sqrMagnitude < (b - pos).sqrMagnitude ? a : b;
            rb.MovePosition(Vector2.MoveTowards(pos, target, moveSpeed * Time.fixedDeltaTime));
        }

    }
    private void Update()
    {
        if (health == 1 && !stunned)
        {
            Color pulse = Color.Lerp(normalColor, hitColor,Mathf.PingPong(Time.time * 3f,1f) * 0.6f);
            SetColor(pulse);
        }
        if (rope == null || health <= 0 || stunned || Time.time <  nextHitTime)
        {
            return;
        }
        if (rope.IsVisible && rope.DistanceTo(transform.position) <= ropeTouchDistance)

        {
            TakeHit();    
        }
        
    }
    private void TakeHit() {
        nextHitTime = Time.time + hitCooldown;
        health--;
        rope.Flash();
        Vector2 hitPoint = rope.ClosestPoint(transform.position);
        Instantiate(hiteffect, hitPoint, Quaternion.identity);
        fx = CombatFeedback.Instance;
        if (health <= 0)
        {
            fg.enemykilled++;
            Instantiate(explosion, transform.position, Quaternion.identity);
            fx.PlaySound(deathSound);
            fx.Shake(finalScreenShake, finalShakeTime);
            fx.SlowMo();
            Destroy(gameObject);
            return;
        }
        fx.PlaySound(hitSound);
        fx.Shake(hitScreenShake, 0.1f);
        UpdateTint();
        Vector2 line = (player2.position - player1.position).normalized;
        Vector2 side = new Vector2(-line.y, line.x) * (Random.value < 0.5f ? -1f : 1f);
        StartCoroutine(PushAndStun(side));
        StartCoroutine(ShakeVisual());

        
    }
    private void UpdateTint()
    {
        float lost = 1f - health/(float) maxHealth;
        normalColor = Color.Lerp(Color.white, lowHealthColor, lost);
        SetColor(normalColor);
    }
     private void SetColor(Color c)
    {
        foreach (SpriteRenderer item in sprite)
            if (item != null) item.color = c;
    }
    private IEnumerator ShakeVisual()
    {
        Transform v = visual;
        Vector3 origin = v.localPosition;
        float t = 0f;
        while (t < shakeTime)
        {
            t += Time.unscaledDeltaTime;
            v.localPosition = origin + (Vector3)(Random.insideUnitCircle * shakeAmount);
            yield return null;
        }
        v.localPosition = origin;
        
    }
    private IEnumerator PushAndStun(Vector2 direction)
    {
        stunned = true;
        SetColor(hitColor);
        
        pushVelocity = direction * pushSpeed;
        yield return new WaitForSeconds(pushTime);
        anim.SetBool("walk",false);
        pushVelocity = Vector2.zero;
        yield return new WaitForSeconds(stunTime);
        anim.SetBool("walk",true);
        
         SetColor(normalColor);
        stunned = false;
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (stunned) return;
        PlayerStun player = other.GetComponentInParent<PlayerStun>();
        if(player!=null)player.stun(playerStunTime);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, ropeTouchDistance);
    }
}
