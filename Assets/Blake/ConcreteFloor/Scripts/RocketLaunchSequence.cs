using System.Collections;
using UnityEngine;

public class RocketLaunchSequence : MonoBehaviour
{
    [Header("Connections")]
    public Transform rocket;
    public Transform lookPoint;
    public WallButtonDoor doorButton;

    [Header("Looking")]
    [Range(5f, 90f)]
    public float lookAngle = 35f;

    [Header("Launch Timing")]
    [Min(0f)]
    public float ignitionDelay = 1.5f;

    [Min(0.1f)]
    public float launchDuration = 8f;

    public float launchHeight = 100f;

    [Range(0f, 1f)]
    public float unlockAtProgress = 0.8f;
    [Header("Launch Effects")]
    public ParticleSystem exhaust;
    public AudioSource launchAudio;

    [Min(0f)]
    public float shakeDuration = 2f;

    [Min(0f)]
    public float shakeStrength = 0.04f;
    private bool launched;

    private void Start()
    {
        if (rocket == null || lookPoint == null || doorButton == null)
        {
            Debug.LogError("Assign all Rocket Launch references.", this);
            enabled = false;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (!enabled || launched || Time.timeScale <= 0f)
            return;

        if (other.GetComponentInParent<Character>() == null)
            return;

        Camera view = Camera.main;

        if (view == null)
            return;

        Vector3 direction = lookPoint.position - view.transform.position;

        if (Vector3.Angle(view.transform.forward, direction) > lookAngle)
            return;

        launched = true;
        StartCoroutine(Launch());
    }

    private IEnumerator Launch()
    {
        CameraShake shake = Camera.main != null
            ? Camera.main.GetComponentInParent<CameraShake>()
            : null;

        // Ignition: exhaust and sound begin before movement.
        if (exhaust != null)
            exhaust.Play(true);

        if (launchAudio != null)
            launchAudio.Play();

        if (shake != null)
            shake.Shake(0.6f, shakeStrength * 0.5f);

        yield return new WaitForSeconds(Mathf.Max(0f, ignitionDelay));

        // Stronger shake at liftoff, fading out naturally.
        if (shake != null)
            shake.Shake(shakeDuration, shakeStrength);

        Vector3 start = rocket.position;
        Vector3 finish = start + Vector3.up * launchHeight;

        float duration = Mathf.Max(0.1f, launchDuration);
        float elapsed = 0f;
        bool unlocked = false;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / duration);

            rocket.position = Vector3.Lerp(
                start, finish, progress * progress);

            if (!unlocked && progress >= unlockAtProgress)
            {
                unlocked = true;
                doorButton.UnlockButton();
            }

            yield return null;
        }

        rocket.position = finish;
        doorButton.UnlockButton();

        if (exhaust != null)
        {
            exhaust.Stop(
                true, ParticleSystemStopBehavior.StopEmitting);
        }
    }
}