using UnityEngine;

public class CameraShake : MonoBehaviour
{
    private Vector3 restingPosition;
    private float remaining;
    private float duration;
    private float strength;

    private void Awake()
    {
        restingPosition = transform.localPosition;
    }

    public void Shake(float seconds, float amount)
    {
        duration = Mathf.Max(0.01f, seconds);
        remaining = duration;
        strength = Mathf.Max(0f, amount);
    }

    private void LateUpdate()
    {
        if (remaining <= 0f)
        {
            transform.localPosition = restingPosition;
            return;
        }

        if (Time.timeScale <= 0f)
            return;

        remaining = Mathf.Max(0f, remaining - Time.deltaTime);
        float fade = remaining / duration;

        transform.localPosition = restingPosition
            + Random.insideUnitSphere * strength * fade;
    }

    private void OnDisable()
    {
        transform.localPosition = restingPosition;
        remaining = 0f;
    }
}