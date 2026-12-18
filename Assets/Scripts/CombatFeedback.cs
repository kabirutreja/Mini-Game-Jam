
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CombatFeedback : MonoBehaviour
{
    public static CombatFeedback Instance {get;private set;}
    public float slowScale = 0.2f;
    public float slowDuration = 0.1f;
    private AudioSource audioSource;
    private Vector3 shakeOrigin;
    private Coroutine shakeRoutine;
    private Coroutine slowRoutine;
    private float normalFixedStep;

    // Start is called before the first frame update
    private void Awake()
    {
        Instance = this;
        audioSource = GetComponent<AudioSource>();
        normalFixedStep = Time.fixedDeltaTime;
    }
    void OnDisable()
    {
        Time.timeScale = 1f;
        Time.fixedDeltaTime = normalFixedStep;
    }

    // Update is called once per frame
    public void PlaySound(AudioClip clip, float volume = 1f)
    {
        audioSource.PlayOneShot(clip, volume);
    }
    public void Shake(float amount, float duration)
    {
        
        shakeOrigin = transform.localPosition;
        shakeRoutine = StartCoroutine(ShakeRoutine(amount,duration));
    }
    private IEnumerator ShakeRoutine(float amount, float duration)
    {
        float t = 0f;
        while (t<duration)
        {
            t+= Time.unscaledDeltaTime;
            float fade = 1f-t/duration;
            transform.localPosition = shakeOrigin + (Vector3)(Random.insideUnitCircle * amount * fade);
            yield return null;
        }
        transform.localPosition = shakeOrigin;
        shakeRoutine= null;
    }
    public void SlowMo()
    {
       
            StartCoroutine(SlowRoutine());
        
    }
    private IEnumerator SlowRoutine()
    {
        Time.timeScale = slowScale;
        Time.fixedDeltaTime = normalFixedStep * slowScale;
        yield return new WaitForSeconds(slowDuration);
        Time.timeScale = 1f;
        Time.fixedDeltaTime = normalFixedStep;
        slowRoutine = null;
    }
}
