using System;
using System.Threading;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterStart : MonoBehaviour
{
    public Rigidbody2D p1;
    public Rigidbody2D p2;
    public float duration = 2.5f;
    private Vector2 p1Start, p2Start;
    private float elapased;
    // Start is called before the first frame update
    void Awake()
    {
        p1Start = p1.position;
        p2Start = p2.position; 
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (elapased >= duration)
        {
            return;
        }
        elapased += Time.fixedDeltaTime;
        float t = Mathf.Clamp01(elapased/duration);
        p1.MovePosition(new Vector2(p1Start.x, Mathf.Lerp(p1Start.y, 0f, t)));
        p2.MovePosition(new Vector2(p2Start.x, Mathf.Lerp(p2Start.y, 0f, t)));
    }
}
