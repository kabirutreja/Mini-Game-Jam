

using System.Threading;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class PlayerStun : MonoBehaviour
{
    [Header("Enemy danger effect")]
    public float dangerStartDistance = 6f;
    public float criticalDistance = 1.2f;
    public float maxDangeeEffect = 0.42f;
    public float maxDangerDesaturation = -45f;
    public float maxDangerChromatic = 0.35f;
    public float dangerSmoothSpeed = 8f;
    //public float safeTime = 1.5f;
    public float deathTimeScale = 0.2f;
    public bool restoreTimeAfterTransition = true;
    public Camera targetCamera;
    public float minCameraRollAngle = 10f;
    public float maxCameraRollAngle = 22f;
    public float cameraZoomAmount = 1.2f;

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
    // Normal baseline values
    private Color baseVigColor;
    private float baseVigIntensity;
    private float baseSaturation;
    private float baseChromatic;
    private float currentDangerFactor;
    public GameObject go;

    // Start is called before the first frame update
    void Awake()
    {
        walk = GetComponent<PlayerWalk>();
        animator = GetComponent<Animator>();
        targetCamera = Camera.main;
    }
    void Start()
    {
        if (postProcessVolume.profile.TryGet(out vignette))
        {
            baseVigColor = vignette.color.value;
            baseVigIntensity = vignette.intensity.value;
            vignette.color.overrideState = true;
            vignette.intensity.overrideState = true;
        }
        if (postProcessVolume.profile.TryGet(out colorAdjustments))
        {
            baseSaturation = colorAdjustments.saturation.value;
            colorAdjustments.saturation.overrideState = true;
        }

        
        if (postProcessVolume.profile.TryGet(out chromaticAberration))
        {
            baseChromatic = chromaticAberration.intensity.value;
            chromaticAberration.intensity.overrideState = true;
        }
    }

    // Update is called once per frame
    public void stun(float duration = 0f)
    {
        
        if (isDead)
        {
            return;
        }
        isDead = true;
        Time.timeScale = deathTimeScale;
        Time.fixedDeltaTime = 0.02f *Time.timeScale;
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
        Quaternion startCamRot = Quaternion.identity;
        Quaternion targetCamRot = Quaternion.identity;
        float startCamZoom = 0f;
        float targetCamZoom = 0f;
        startCamRot = targetCamera.transform.rotation;
        float direction = Random.value>0.5f ? 1f : -1f;
        float randomTilt = Random.Range(minCameraRollAngle,maxCameraRollAngle) * direction;
        targetCamRot = startCamRot * Quaternion.Euler(0f,0f,randomTilt);
       
        startCamZoom = targetCamera.orthographicSize;

        targetCamZoom = Mathf.Max(0.5f, startCamZoom-cameraZoomAmount);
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
            targetCamera.transform.rotation = Quaternion.Slerp(startCamRot,targetCamRot,t);
            targetCamera.orthographicSize = Mathf.Lerp(startCamZoom,targetCamZoom,t);
            yield return null;
        }
        vignette.color.value = deathVignetteColor;
        vignette.intensity.value = deathVignetteIntensity;
        colorAdjustments.saturation.value = deathSaturation;
        colorAdjustments.contrast.value = deathContrast;
        colorAdjustments.postExposure.value = deathPostExposure;
        chromaticAberration.intensity.value = deathChromaticAberration;
        go.SetActive(true);
        if (restoreTimeAfterTransition)
        {
            Time.timeScale = 1f;
            Time.fixedDeltaTime = 0.02f;
        }
        yield return new WaitForSecondsRealtime(1f);
        float resetElapsed = 0f;
        while(resetElapsed < 1f)
        {
            resetElapsed += Time.unscaledDeltaTime;
            float t = Mathf.SmoothStep(0f,1f,resetElapsed/1f);
            targetCamera.transform.rotation = Quaternion.Slerp(targetCamRot,startCamRot,t);
            yield return null;
        }
        targetCamera.transform.rotation = startCamRot;
        targetCamera.orthographicSize = startCamZoom;
        
    }
    void Update()
    {
        if (isDead)
        {
            return;
        }
        float closestDist = GetClosestEnemyDistance();
        float targetDanger = Mathf.InverseLerp(dangerStartDistance, criticalDistance, closestDist);
        currentDangerFactor = Mathf.Lerp(currentDangerFactor, targetDanger, Time.deltaTime * dangerSmoothSpeed);

        
        vignette.color.value = Color.Lerp(baseVigColor, deathVignetteColor, currentDangerFactor);

        vignette.intensity.value = Mathf.Lerp(baseVigIntensity, maxDangeeEffect, currentDangerFactor);
        colorAdjustments.saturation.value = Mathf.Lerp(baseSaturation, maxDangerDesaturation, currentDangerFactor);


    chromaticAberration.intensity.value = Mathf.Lerp(baseChromatic, maxDangerChromatic, currentDangerFactor);
    }

    private float GetClosestEnemyDistance()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        float minDistance = Mathf.Infinity;
        Vector3 playerPos = transform.position;

        for (int i = 0; i < enemies.Length; i++)
        {
            float dist = Vector2.Distance(playerPos, enemies[i].transform.position);
            if (dist < minDistance)
            {
                minDistance = dist;
            }

        }

        return minDistance;
    }
    
}
