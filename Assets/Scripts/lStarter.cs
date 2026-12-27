using System.Timers;
using System;
using System.Threading;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class lStarter : MonoBehaviour
{
    public CanvasGroup introCG;
    public TMP_Text Titletext;
    public string levelName = "LEVEL 1";
    public PlayerWalk playerWalk;
    public PlayerWalk p2;
    public float textFadeinDuration = 0.8f;
    public float holdDuration = 1.5f;
    public float fadeOutDuration = 1.2f;
    public CameraFollow cf;
    // Start is called before the first frame update
    void Awake()
    {
        StartCoroutine(PlayLevelintro());
    }
    private IEnumerator PlayLevelintro()
    {
        cf.enabled = false;
        playerWalk.enabled = false;
        p2.enabled = false;
        introCG.gameObject.SetActive(true);
        introCG.alpha = 1f;
        introCG.blocksRaycasts = true;
        SetTextAlpha(0f);
        float elapsed = 0f;

        while(elapsed< textFadeinDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.SmoothStep(0f,1f,elapsed/textFadeinDuration);
            SetTextAlpha(alpha);
            yield return null;
        }
        SetTextAlpha(1f);
        yield return new WaitForSeconds(holdDuration);


        elapsed = 0f;
        while(elapsed< fadeOutDuration)
        {
            elapsed += Time.deltaTime;
            introCG.alpha =  Mathf.SmoothStep(1f,0f,elapsed/fadeOutDuration);
            yield return null;
        }
        introCG.alpha = 0f;
        introCG.blocksRaycasts = false;
        introCG.gameObject.SetActive(false);

        playerWalk.enabled = true;
        cf.enabled = true;
        p2.enabled = true;
    }
    private void SetTextAlpha(float alpha)
    {
        Color c = Titletext.color;
        c.a = alpha;
        Titletext.color = c;
    }

}
