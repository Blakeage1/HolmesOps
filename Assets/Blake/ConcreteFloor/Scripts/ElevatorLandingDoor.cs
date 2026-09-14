using System.Collections;
using UnityEngine;

public class ElevatorLandingDoor : MonoBehaviour, IElevatorDoor
{
    public Transform doorHinge;
    public GameObject roomLights;

    public float openAngle = -94f;
    public float doorSpeed = 60f;

    [Min(0f)]
    public float delayBeforeOpening = 0.5f;

    [Min(0f)]
    public float lightDelay = 1f;

    public bool IsOpen { get; private set; }
    public bool IsClosed { get; private set; }

    private Quaternion closedRotation;
    private Quaternion openRotation;
    private bool activated;

    private void Start()
    {
        if (doorHinge == null)
        {
            Debug.LogError("Assign the landing door's hinge.", this);
            enabled = false;
            return;
        }

        closedRotation = doorHinge.localRotation;
        openRotation = closedRotation
            * Quaternion.Euler(0f, openAngle, 0f);

        IsClosed = true;

        if (roomLights != null)
            roomLights.SetActive(false);
    }

    public void OpenOnArrival()
    {
        if (!enabled || activated)
            return;

        activated = true;
        StartCoroutine(ArrivalSequence());
    }

    private IEnumerator ArrivalSequence()
    {
        yield return new WaitForSeconds(delayBeforeOpening);

        StartCoroutine(RevealLights());
        yield return Reopen();
    }

    public IEnumerator Reopen()
    {
        IsOpen = false;
        IsClosed = false;

        while (Quaternion.Angle(
            doorHinge.localRotation, openRotation) > 0.1f)
        {
            doorHinge.localRotation = Quaternion.RotateTowards(
                doorHinge.localRotation,
                openRotation,
                Mathf.Max(1f, doorSpeed) * Time.deltaTime);

            yield return null;
        }

        doorHinge.localRotation = openRotation;
        IsOpen = true;
    }
    public IEnumerator CloseWhenClear(ElevatorSafetyZone doorwayZone)
    {
        if (IsClosed)
            yield break;

        if (!IsOpen || doorwayZone == null || doorwayZone.IsOccupied())
            yield break;

        IsOpen = false;
        IsClosed = false;

        while (Quaternion.Angle(
            doorHinge.localRotation, closedRotation) > 0.1f)
        {
            if (doorwayZone.IsOccupied())
            {
                yield return Reopen();
                yield break;
            }

            doorHinge.localRotation = Quaternion.RotateTowards(
                doorHinge.localRotation,
                closedRotation,
                Mathf.Max(1f, doorSpeed) * Time.deltaTime);

            yield return null;
        }

        if (doorwayZone.IsOccupied())
        {
            yield return Reopen();
            yield break;
        }

        doorHinge.localRotation = closedRotation;
        IsClosed = true;
    }
    public IEnumerator CloseSafely(
        ElevatorSafetyZone boardingZone,
        ElevatorSafetyZone doorwayZone,
        Collider playerBody)
    {
        if (!IsOpen ||
            !SafeToClose(boardingZone, doorwayZone, playerBody))
        {
            yield break;
        }

        IsOpen = false;
        IsClosed = false;

        while (Quaternion.Angle(
            doorHinge.localRotation, closedRotation) > 0.1f)
        {
            if (!SafeToClose(boardingZone, doorwayZone, playerBody))
            {
                yield return Reopen();
                yield break;
            }

            doorHinge.localRotation = Quaternion.RotateTowards(
                doorHinge.localRotation,
                closedRotation,
                Mathf.Max(1f, doorSpeed) * Time.deltaTime);

            yield return null;
        }

        if (!SafeToClose(boardingZone, doorwayZone, playerBody))
        {
            yield return Reopen();
            yield break;
        }

        doorHinge.localRotation = closedRotation;
        IsClosed = true;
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
        yield return new WaitForSeconds(lightDelay);

        if (roomLights != null)
            roomLights.SetActive(true);
    }
}