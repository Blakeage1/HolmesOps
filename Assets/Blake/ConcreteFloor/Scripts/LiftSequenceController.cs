using System.Collections;
using UnityEngine;

public class LiftSequenceController : MonoBehaviour
{
    [Header("Lift")]
    [SerializeField] private OneWayLiftController lift;

    [Header("Door")]
    [SerializeField] private Transform doorPanel;
    [SerializeField] private Transform doorOpenPoint;
    [SerializeField] private Transform doorClosedPoint;
    [SerializeField] private float doorSpeed = 2f;

    [Header("Sequence Timing")]
    [Min(0f)]
    [SerializeField] private float delayAfterDoorCloses = 0.5f;

    [Min(0f)]
    [SerializeField] private float delayBetweenLights = 0.25f;

    [Header("Optional Horde Reveal")]
    [SerializeField] private bool activateHordeDuringSequence;
    [SerializeField] private GameObject hordeRoot;
    [SerializeField] private bool disableHordeAtStart;

    [Header("Optional Reveal Lights")]
    [SerializeField] private GameObject[] revealLights;
    [SerializeField] private bool disableLightsAtStart;

    [Header("Button Visual")]
    [SerializeField] private Renderer buttonRenderer;

    [Header("Optional Entrance To Close Before Travel")]
    [SerializeField] private ElevatorLandingDoor entranceDoorToClose;
    [SerializeField] private ElevatorSafetyZone entranceDoorway;

    private bool sequenceRunning;
    private MaterialPropertyBlock buttonColours;
    private Color previousButtonColour = Color.magenta;

    private void Awake()
    {
        if (doorPanel != null && doorOpenPoint != null)
            doorPanel.localPosition = doorOpenPoint.localPosition;

        if (disableHordeAtStart && hordeRoot != null)
            hordeRoot.SetActive(false);

        if (disableLightsAtStart && revealLights != null)
        {
            foreach (GameObject revealLight in revealLights)
            {
                if (revealLight != null)
                    revealLight.SetActive(false);
            }
        }
    }

    private void Update()
    {
        if (buttonRenderer == null || lift == null)
            return;

        Color colour;

        if (sequenceRunning || lift.IsMoving || lift.HasCompleted)
            colour = Color.red;
        else if (lift.IsUnlocked)
            colour = Color.green;
        else
            colour = Color.black;

        if (colour == previousButtonColour)
            return;

        if (buttonColours == null)
            buttonColours = new MaterialPropertyBlock();

        buttonRenderer.GetPropertyBlock(buttonColours);
        buttonColours.SetColor("_BaseColor", colour);
        buttonColours.SetColor("_Color", colour);
        buttonRenderer.SetPropertyBlock(buttonColours);

        previousButtonColour = colour;
    }

    private void OnTriggerEnter(Collider other)
    {
        TryActivate(other);
    }

    private void OnTriggerStay(Collider other)
    {
        TryActivate(other);
    }

    private void TryActivate(Collider other)
    {
        if (!isActiveAndEnabled || sequenceRunning || lift == null)
            return;

        if (Time.timeScale <= 0f)
            return;

        Character player = other.GetComponentInParent<Character>();

        if (player == null)
            return;

        if (!lift.IsUnlocked || lift.IsMoving || lift.HasCompleted)
            return;

        // Assign both optional entrance references, or neither.
        if ((entranceDoorToClose == null) != (entranceDoorway == null))
            return;

        if (entranceDoorToClose != null)
        {
            if (!entranceDoorToClose.isActiveAndEnabled ||
                entranceDoorway.IsOccupied())
            {
                return;
            }
        }

        StartCoroutine(RunSequence());
    }

    private IEnumerator RunSequence()
    {
        sequenceRunning = true;

        // Close this lift's own door.
        yield return MoveDoor(doorClosedPoint);

        // Optionally close the original main-elevator entrance.
        if (entranceDoorToClose != null)
        {
            yield return entranceDoorToClose.CloseWhenClear(
                entranceDoorway);

            if (!entranceDoorToClose.IsClosed)
            {
                // Restore access if the entrance couldn't close.
                yield return MoveDoor(doorOpenPoint);
                sequenceRunning = false;
                yield break;
            }
        }

        // Pause after closing, before the reveal and movement.
        yield return new WaitForSeconds(delayAfterDoorCloses);

        if (activateHordeDuringSequence && hordeRoot != null)
            hordeRoot.SetActive(true);

        if (revealLights != null)
        {
            foreach (GameObject revealLight in revealLights)
            {
                if (revealLight != null)
                    revealLight.SetActive(true);

                yield return new WaitForSeconds(delayBetweenLights);
            }
        }

        if (!lift.BeginMove())
        {
            yield return MoveDoor(doorOpenPoint);
            sequenceRunning = false;
            yield break;
        }

        while (lift.IsMoving)
            yield return null;

        // Open this lift's door after arriving.
        yield return MoveDoor(doorOpenPoint);

        sequenceRunning = false;
    }

    private IEnumerator MoveDoor(Transform target)
    {
        if (doorPanel == null || target == null)
            yield break;

        Vector3 targetPosition = target.localPosition;

        while ((doorPanel.localPosition - targetPosition).sqrMagnitude
               > 0.0001f)
        {
            doorPanel.localPosition = Vector3.MoveTowards(
                doorPanel.localPosition,
                targetPosition,
                Mathf.Max(0.01f, doorSpeed) * Time.deltaTime);

            yield return null;
        }

        doorPanel.localPosition = targetPosition;
    }
}