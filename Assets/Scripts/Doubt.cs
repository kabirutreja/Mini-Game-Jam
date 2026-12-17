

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
    public Color hitColor = Color.red;
    public ParticleSystem explosion;
    private Transform player1, player2;
    private Rope rope;
    private Rigidbody2D rb;
    private Color normalColor;
    private int health;
    private bool stunned;
    private float nextHitTime;
    private Vector2 pushVelocity;

    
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
        normalColor = Color.white;
    }
    private void FixedUpdate()
    {
        if (stunned)
        {
            rb.MovePosition(rb.position + pushVelocity * Time.fixedDeltaTime);
            return;
        }
        Vector2 pos = rb.position;
        Vector2 a = player1.position;
        Vector2 b = player2.position;
        Vector2 target = (a - pos).sqrMagnitude < (b - pos).sqrMagnitude ? a : b;
        rb.MovePosition(Vector2.MoveTowards(pos, target, moveSpeed * Time.fixedDeltaTime));
    }
    private void Update()
    {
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
        if (health <= 0)
        {
            Instantiate(explosion, transform.position, Quaternion.identity);
            Destroy(gameObject);
            return;
        }
        Vector2 line = (player2.position - player1.position).normalized;
        Vector2 side = new Vector2(-line.y, line.x) * (Random.value < 0.5f ? -1f : 1f);
        StartCoroutine(PushAndStun(side));

        
    }
    private IEnumerator PushAndStun(Vector2 direction)
    {
        stunned = true;
        foreach (SpriteRenderer item in sprite)
    {
        item.color = hitColor;
    }
        
        pushVelocity = direction * pushSpeed;
        yield return new WaitForSeconds(pushTime);
        pushVelocity = Vector2.zero;
        yield return new WaitForSeconds(stunTime);
        
         foreach (SpriteRenderer item in sprite)
    {
        item.color = normalColor;
    }
        stunned = false;
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (stunned) return;
        PlayerStun player = other.GetComponentInParent<PlayerStun>();
        //player.Stun(playerStunTime);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, ropeTouchDistance);
    }
}
