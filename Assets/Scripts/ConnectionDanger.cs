using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ConnectionDanger : MonoBehaviour
{
    public Rope rope;
    public PlayerStun p1;
    public PlayerStun p2;
    [Range(0f, 1f)] public float dangerAt = 0.85f;
    [Range(0f, 1f)] public float safeAt = 0.7f;
    public float countdown = 3f;
    public float stunTime = 2f;
    public float graceTime = 2f;
    public TMP_Text countdownText;
    public GameObject warningUI;
    public AudioClip warningSound;
    public AudioClip failSound;
    private float timeLeft;
    private bool inDanger;
    private int lastSecond;
    private float graceUntil;

    // Start is called before the first frame update
    void Start()
    {
        SetUI(false);
    }

    // Update is called once per frame
    void Update()
    {
        bool tooFar = !rope.IsVisible || (inDanger ? rope.Tension > safeAt : rope.Tension >= dangerAt);
        if (Time.time<graceUntil)
        {
            tooFar = false;
        }
        if (tooFar && !inDanger)
        {
            inDanger = true;
            timeLeft = countdown;
            lastSecond = -1;
            SetUI(true);
        }
        else if (!tooFar && inDanger)
        {
            inDanger = false;
            SetUI(false);
        }

        if (!inDanger)
        { 
            return;
        }

        timeLeft -= Time.deltaTime;
        int second = Mathf.Max(0, Mathf.CeilToInt(timeLeft));
        if (second != lastSecond)
        {
            lastSecond = second;
            if (countdownText != null) countdownText.text = second.ToString();
            if (CombatFeedback.Instance != null) CombatFeedback.Instance.PlaySound(warningSound);
        }
        if (timeLeft <= 0f)
        {
             Fail();
        }
        
    
    }
    private void Fail()
    {
        inDanger = false;
        SetUI(false);
        CombatFeedback.Instance.PlaySound(failSound);
        CombatFeedback.Instance.Shake(0.2f, 0.3f);
        graceUntil = Time.time + stunTime + graceTime;
        p1.stun(stunTime);
        p2.stun(stunTime);

    }
    private void SetUI(bool on)
    {
        warningUI.SetActive(on);
        countdownText.gameObject.SetActive(on);
    }
}
