
using System.Xml.Schema;
using System;
using System.Threading;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class PlayerStun : MonoBehaviour
{
    //public float safeTime = 1.5f;
    private PlayerWalk walk;
    private Animator animator;
    private bool isDead;
    private bool busy;
    [SerializeField] private ParticleSystem deathParticles;
    [SerializeField] private Volume postProcessVolume;
    [SerializeField] private float transitionDuration = 1.5f;
    [SerializeField] private Color deathVignetteColor = new Color(0.75f, 0.02f, 0.02f, 1f);

    [SerializeField] private float deathVignetteIntensity = 0.55f;
    public float deathSaturation = -100f;
    [SerializeField] private float deathContrast = 25f;
    [SerializeField] private float deathChromaticAberration = 0.7f;
    public float deathPostExposure = -0.8f;
    private Vignette vignette;
    private ColorAdjustments colorAdjustments;
    private ChromaticAberration chromaticAberration;

    // Start is called before the first frame update
    void Awake()
    {
        walk = GetComponent<PlayerWalk>();
        animator = GetComponent<Animator>();
    }
    void Start()
    {
        postProcessVolume.profile.TryGet(out vignette);
        postProcessVolume.profile.TryGet(out colorAdjustments);
        postProcessVolume.profile.TryGet(out chromaticAberration);
    }

    // Update is called once per frame
    public void stun(float duration = 0f)
    {
        if (isDead)
        {
            return;
        }
        isDead = true;
        deathParticles.transform.position = transform.position;
        deathParticles.Play();
        walk.enabled = false;
        animator.SetBool("isWalking",false);
        animator.SetTrigger("dead");
       
            StartCoroutine(DeathRoutine());
       
    }
    private IEnumerator DeathRoutine()
    {
        vignette.color.overrideState = true;
        vignette.intensity.overrideState = true;
        colorAdjustments.saturation.overrideState = true;
        colorAdjustments.contrast.overrideState = true;
        colorAdjustments.postExposure.overrideState = true;
        chromaticAberration.intensity.overrideState = true;
        Color startVigColor = Color.black;
        float startVigIntensity = 0.331f;
        float startSat = 0f;
        float startCon = 20.1f;
        float startExp = 0f;
        float startChrom = 0f;
        float elapsed = 0f;
        while(elapsed < transitionDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.SmoothStep(0f,1f,elapsed/transitionDuration);
            vignette.color.value = Color.Lerp(startVigColor,deathVignetteColor,t);
            vignette.intensity.value = Mathf.Lerp(startVigIntensity,deathVignetteIntensity,t);
            colorAdjustments.saturation.value = Mathf.Lerp(startSat,deathSaturation,t);
            colorAdjustments.contrast.value = Mathf.Lerp(startCon,deathContrast,t);
            colorAdjustments.postExposure.value = Mathf.Lerp(startExp,deathPostExposure,t);
            chromaticAberration.intensity.value = Mathf.Lerp(startChrom,deathChromaticAberration,t);
            yield return null;
        }
        vignette.color.value = deathVignetteColor;
        vignette.intensity.value = deathVignetteIntensity;
        colorAdjustments.saturation.value = deathSaturation;
        colorAdjustments.contrast.value = deathContrast;
        colorAdjustments.postExposure.value = deathPostExposure;
        chromaticAberration.intensity.value = deathChromaticAberration;
    }
    
}
