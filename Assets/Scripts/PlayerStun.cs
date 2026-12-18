using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStun : MonoBehaviour
{
    public float safeTime = 1.5f;
    private PlayerWalk walk;
    private Animator animator;
    private bool busy;
    // Start is called before the first frame update
    void Awake()
    {
        walk = GetComponent<PlayerWalk>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    public void stun(float duration)
    {
       if (!busy)
       {
            //StartCoroutine(Run(duration));
       } 
    }
    private IEnumerator Run(float duration)
    {
        busy  = true;
        walk.enabled = false;
        animator.SetBool("isWalking", false);
        yield return new WaitForSeconds(duration);
        walk.enabled = true;
        yield return new WaitForSeconds(safeTime);
        busy = false;
    }
}
