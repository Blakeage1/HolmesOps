using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class RocketElevatorController : MonoBehaviour
{
    [Header("Floor Stops")]
    [SerializeField] private Transform[] stops;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float stoppingDistance = 0.01f;

    private Rigidbody elevatorBody;
    private int currentStop;
    private bool isMoving;
    private bool nextFloorUnlocked;

    public bool IsMoving => isMoving;
    public int CurrentFloor => currentStop + 1;

    public bool CanDepart =>
        nextFloorUnlocked &&
        !isMoving &&
        stops != null &&
        currentStop + 1 < stops.Length &&
        stops[currentStop + 1] != null;
    private void Awake()
    {
        elevatorBody = GetComponent<Rigidbody>();
        currentStop = 0;
        nextFloorUnlocked = false;
    }

    public bool UnlockFromFloor(int floorNumber)
    {
        int floorIndex = floorNumber - 1;

        // Only the trigger belonging to the current floor can unlock it.
        if (floorIndex != currentStop)
            return false;

        // There is no next floor after the final stop.
        if (currentStop >= stops.Length - 1)
            return false;

        nextFloorUnlocked = true;
        Debug.Log($"Elevator unlocked from Floor {floorNumber}.");

        return true;
    }

    // Prevent the old pressure plate from bypassing door safety.
    public void MoveToNextFloor()
    {
        Debug.LogWarning("Use the lift button's safe departure sequence.", this);
    }

    public bool TryDepart(
    IElevatorDoor door,
    ElevatorSafetyZone boardingZone,
    ElevatorSafetyZone doorwayZone,
    Collider playerBody,
    ElevatorLandingDoor secondDoor = null,
    ElevatorSafetyZone secondDoorwayZone = null)
    {
        if (!CanDepart ||
            door == null || !door.IsClosed ||
            boardingZone == null || doorwayZone == null ||
            playerBody == null ||
            !boardingZone.ContainsFully(playerBody) ||
            doorwayZone.IsOccupied())
        {
            return false;
        }

        // A partially assigned second entrance must block departure.
        if ((secondDoor == null) != (secondDoorwayZone == null))
            return false;

        if (secondDoor != null)
        {
            if (!secondDoor.IsClosed ||
                secondDoorwayZone.IsOccupied())
            {
                return false;
            }
        }

        nextFloorUnlocked = false;
        isMoving = true;
        StartCoroutine(MoveRoutine(currentStop + 1));
        return true;
    }
    private IEnumerator MoveRoutine(int targetIndex)
    {
        isMoving = true;
        Vector3 targetPosition = stops[targetIndex].position;

        while ((elevatorBody.position - targetPosition).sqrMagnitude >
               stoppingDistance * stoppingDistance)
        {
            Vector3 nextPosition = Vector3.MoveTowards(
                elevatorBody.position,
                targetPosition,
                moveSpeed * Time.fixedDeltaTime
            );

            elevatorBody.MovePosition(nextPosition);
            yield return new WaitForFixedUpdate();
        }

        elevatorBody.MovePosition(targetPosition);

        currentStop = targetIndex;
        isMoving = false;

        Debug.Log($"Elevator arrived at Floor {currentStop + 1}.");
    }
}