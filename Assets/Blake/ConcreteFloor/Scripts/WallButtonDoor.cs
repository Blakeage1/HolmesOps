using System.Collections;
using UnityEngine;

public class WallButtonDoor : MonoBehaviour, IElevatorDoor
{
    [Header("Door")]
    public Transform doorHinge;
    public float openAngle = -94f;
    public float doorSpeed = 60f;
    public bool buttonAvailable = true;
    [Header("Button Colour")]
    public Renderer buttonRenderer;
    public Light buttonLight;

    [Header("Zombie Reveal")]
    public GameObject elevatorLights;
    public float revealDelay = 2f;

    [Header("Optional Warning Light")]
    public Light warningLight;
    public float flashInterval = 0.25f;

    private bool activated;
    private Quaternion closedRotation;

    public bool IsOpen { get; private set; }
    public bool IsClosed { get; private set; }
    private Quaternion openRotation;
    private MaterialPropertyBlock buttonColour;

    private void Start()
    {
        if (doorHinge == null)
        {
            Debug.LogError("Assign the Door Hinge.", this);
            enabled = false;
            return;
        }

        closedRotation = doorHinge.localRotation;
        IsClosed = true;

        openRotation = closedRotation
            * Quaternion.Euler(0f, openAngle, 0f);

        buttonColour = new MaterialPropertyBlock();
        SetButtonColour(buttonAvailable ? Color.green : Color.black);

        if (elevatorLights != null)
            elevatorLights.SetActive(false);

        if (warningLight != null)
            warningLight.enabled = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!enabled || activated || !buttonAvailable)
            return;

        // Recognise your project's player character.
        if (other.GetComponentInParent<Character>() == null)
            return;

        activated = true;
        SetButtonColour(Color.red);

        StartCoroutine(OpenDoor());
        StartCoroutine(RevealLights());
    }
    public void UnlockButton()
    {
        buttonAvailable = true;

        if (!activated)
            SetButtonColour(Color.green);
    }

    private void OnTriggerStay(Collider other)
    {
        OnTriggerEnter(other);
    }
    private IEnumerator OpenDoor()
    {
        IsOpen = false;
        IsClosed = false;

        float flashTimer = 0f;

        if (warningLight != null)
            warningLight.enabled = true;

        while (Quaternion.Angle(
            doorHinge.localRotation, openRotation) > 0.1f)
        {
            doorHinge.localRotation = Quaternion.RotateTowards(
                doorHinge.localRotation,
                openRotation,
                Mathf.Max(1f, doorSpeed) * Time.deltaTime);

            flashTimer += Time.deltaTime;

            if (flashTimer >= Mathf.Max(0.05f, flashInterval))
            {
                flashTimer = 0f;

                if (warningLight != null)
                    warningLight.enabled = !warningLight.enabled;
            }

            yield return null;
        }

        doorHinge.localRotation = openRotation;
        IsOpen = true;

        if (warningLight != null)
            warningLight.enabled = false;
    }
    public IEnumerator Reopen()
    {
        yield return OpenDoor();
    }
    public IEnumerator CloseSafely(
        ElevatorSafetyZone boardingZone,
        ElevatorSafetyZone doorwayZone,
        Collider playerBody)
    {
        // Only start closing a fully opened door.
        if (!IsOpen)
            yield break;

        if (!SafeToClose(boardingZone, doorwayZone, playerBody))
            yield break;

        IsOpen = false;
        IsClosed = false;

        float flashTimer = 0f;

        if (warningLight != null)
            warningLight.enabled = true;

        while (Quaternion.Angle(
            doorHinge.localRotation, closedRotation) > 0.1f)
        {
            // Check throughout closing, not just at the start.
            if (!SafeToClose(boardingZone, doorwayZone, playerBody))
            {
                yield return OpenDoor();
                yield break;
            }

            doorHinge.localRotation = Quaternion.RotateTowards(
                doorHinge.localRotation,
                closedRotation,
                Mathf.Max(1f, doorSpeed) * Time.deltaTime);

            flashTimer += Time.deltaTime;

            if (flashTimer >= Mathf.Max(0.05f, flashInterval))
            {
                flashTimer = 0f;

                if (warningLight != null)
                    warningLight.enabled = !warningLight.enabled;
            }

            yield return null;
        }

        // Check again before approving departure.
        if (!SafeToClose(boardingZone, doorwayZone, playerBody))
        {
            yield return OpenDoor();
            yield break;
        }

        doorHinge.localRotation = closedRotation;
        IsClosed = true;

        if (warningLight != null)
            warningLight.enabled = false;
    }

    private bool SafeToClose(
        ElevatorSafetyZone boardingZone,
        ElevatorSafetyZone doorwayZone,
        Collider playerBody)
    {
        return boardingZone != null
            && doorwayZone != null
            && playerBody != null
            && boardingZone.ContainsFully(playerBody)
            && !doorwayZone.IsOccupied();
    }

    private IEnumerator RevealLights()
    {
        yield return new WaitForSeconds(Mathf.Max(0f, revealDelay));

        if (elevatorLights != null)
            elevatorLights.SetActive(true);
    }

    private void SetButtonColour(Color colour)
    {
        if (buttonRenderer != null)
        {
            buttonRenderer.GetPropertyBlock(buttonColour);
            buttonColour.SetColor("_BaseColor", colour);
            buttonColour.SetColor("_Color", colour);
            buttonRenderer.SetPropertyBlock(buttonColour);
        }

        if (buttonLight != null)
            buttonLight.color = colour;
    }
}