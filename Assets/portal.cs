
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class portal : MonoBehaviour
{
    public bool unlocked;
    public sceneManager sm;
    public Animator transitionAnim;
    // Start is called before the first frame update
    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("a");
        if (unlocked)
        {
            if (other.CompareTag("p1") ||other.CompareTag("p2"))
            {
                sm.LoadScene();
            }
        }
    }
    public void retry()
    {
        transitionAnim.SetTrigger("end");
        sm.SceneName = "SampleScene";
        sm.LoadScene();
    }
}
