using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class finishgame : MonoBehaviour
{
    [SerializeField]public float enemykilled = 0;
    [SerializeField]public float targetenemy = 3;
    public sceneManager sm;
    public GameObject portal;
    public Sprite lit;


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (enemykilled == targetenemy)
        {
            portal.GetComponent<SpriteRenderer>().sprite = lit;
            portal.GetComponent<portal>().unlocked = true;
            //all killed(finish game)
            //make a quick transition and change the scene
            //sm.LoadScene();

        }
    }
}
