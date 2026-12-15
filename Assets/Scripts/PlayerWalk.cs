using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerWalk : MonoBehaviour
{
    public float moveSpeed = 5f;
    private Rigidbody2D rb;
    private Animator animator;
    public bool isheart = false;
    public GameObject leftleg;
    public GameObject rightleg;

    Vector2 movement;
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }
    void Update()
    {
        movement = Vector2.zero;
        if (!isheart)
        {
            if (Input.GetKey(KeyCode.W))
            {
                movement.y = 1;
            }
            if (Input.GetKey(KeyCode.S))
            {
                movement.y = -1;
            }
            if (Input.GetKey(KeyCode.A))
            {
                movement.x = -1;
            }
            if (Input.GetKey(KeyCode.D))
            {
                movement.x = 1;
            }
        }
        else
        {
            if (Input.GetKey(KeyCode.UpArrow))
            {
                movement.y = 1;
            }
            if (Input.GetKey(KeyCode.DownArrow))
            {
                movement.y = -1;
            }
            if (Input.GetKey(KeyCode.LeftArrow))
            {
                movement.x = -1;
            }
            if (Input.GetKey(KeyCode.RightArrow))
            {
                movement.x = 1;
            }
        }
        // Handle input
        movement.Normalize();
        bool isWalking = movement.sqrMagnitude > 0;
        animator.SetBool("isWalking", isWalking);
        if (movement.x < 0)
        {
            transform.localScale = new Vector3(-0.5f, 0.5f, 0.5f);
            if(!isheart)
            {
                rightleg.GetComponent<SpriteRenderer>().sortingOrder = 1;
                leftleg.GetComponent<SpriteRenderer>().sortingOrder = 0;
            }
            else
            {
                rightleg.GetComponent<SpriteRenderer>().sortingOrder = 5;
                leftleg.GetComponent<SpriteRenderer>().sortingOrder = 4;
            }
        }
        else if (movement.x > 0)
        {
            transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
            if(!isheart)
            {
                rightleg.GetComponent<SpriteRenderer>().sortingOrder = 0;
                leftleg.GetComponent<SpriteRenderer>().sortingOrder = 1;
            }
            else
            {
                rightleg.GetComponent<SpriteRenderer>().sortingOrder = 4;
                leftleg.GetComponent<SpriteRenderer>().sortingOrder = 5;
            }
        }
    }


    // Update is called once per frame
    void FixedUpdate()
    {
        // Handle movement
        rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);
        
    }
}
