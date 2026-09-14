using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LiftButton : MonoBehaviour
{
    [System.Serializable]
    public class FloorConnection
    {
        public int floorNumber;

        [Tooltip("Assign WallButtonDoor or ElevatorLandingDoor.")]
        public MonoBehaviour door;

        public ElevatorSafetyZone doorwayZone;
        [Header("Optional Second Entrance")]
        public ElevatorLandingDoor secondDoor;
        public ElevatorSafetyZone secondDoorwayZone;

        public IElevatorDoor Door => door as IElevatorDoor;
    }

    [Header("Connections")]
    public RocketElevatorController elevator;
    public ElevatorSafetyZone boardingZone;
    public Renderer buttonRenderer;

    [Header("Floor Doors")]
    public FloorConnection[] floors;

    [Header("Timing")]
    [Min(0f)]
    public float delayAfterClosing = 1.5f;

    private bool busy;
    private bool ready;
    private MaterialPropertyBlock colours;
    private Color previousColour;

    private void Start()
    {
        if (elevator == null ||
            boardingZone == null ||
            buttonRenderer == null ||
            floors == null || floors.Length == 0)
        {
            Fail("Assign the lift references and floor connections.");
            return;
        }

        HashSet<int> floorNumbers = new HashSet<int>();

        foreach (FloorConnection floor in floors)
        {
            if (floor == null ||
                floor.floorNumber < 1 ||
                floor.door == null ||
                floor.Door == null ||
                floor.doorwayZone == null ||
                !floorNumbers.Add(floor.floorNumber))
            {
                Fail("Check floor numbers, door scripts and doorway zones.");
                return;
            }
        }

        colours = new MaterialPropertyBlock();
        previousColour = Color.magenta;
        ready = true;
        UpdateColour();
    }

    private void Fail(string message)
    {
        Debug.LogError(message, this);
        enabled = false;
    }

    private FloorConnection CurrentConnection()
    {
        foreach (FloorConnection floor in floors)
        {
            if (floor.floorNumber == elevator.CurrentFloor)
                return floor;
        }

        return null;
    }

    private bool Available()
    {
        FloorConnection floor = CurrentConnection();

        return elevator.CanDepart &&
               floor != null &&
               floor.door != null &&
               floor.door.isActiveAndEnabled;
    }

    private void Update()
    {
        UpdateColour();
    }

    private void UpdateColour()
    {
        Color colour = elevator.IsMoving
            ? Color.red
            : Available() ? Color.green : Color.black;

        if (colour == previousColour)
            return;

        buttonRenderer.GetPropertyBlock(colours);
        colours.SetColor("_BaseColor", colour);
        colours.SetColor("_Color", colour);
        buttonRenderer.SetPropertyBlock(colours);

        previousColour = colour;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!ready || busy || !Available())
            return;

        Character player = other.GetComponentInParent<Character>();

        if (player == null)
            return;

        FloorConnection floor = CurrentConnection();

        if (!floor.Door.IsOpen)
            return;

        Rigidbody body = other.attachedRigidbody;
        CapsuleCollider playerBody = body != null
            ? body.GetComponent<CapsuleCollider>()
            : other as CapsuleCollider;

        if (playerBody == null)
        {
            Debug.LogWarning("Could not find the player's capsule.", this);
            return;
        }

        if (!boardingZone.ContainsFully(playerBody) ||
            floor.doorwayZone.IsOccupied())
        {
            Debug.Log("Step fully aboard and clear the doorway.", this);
            return;
        }

        busy = true;
        StartCoroutine(Depart(floor, playerBody));
    }

    private IEnumerator Depart(
        FloorConnection floor,
        Collider playerBody)
    {
        IElevatorDoor door = floor.Door;

        yield return door.CloseSafely(
            boardingZone, floor.doorwayZone, playerBody);

        if (!door.IsClosed)
        {
            Debug.Log("Departure cancelled. Approach the button again.", this);
            busy = false;
            yield break;
        }

        yield return new WaitForSeconds(delayAfterClosing);

        if (!Available() ||
            elevator.CurrentFloor != floor.floorNumber ||
            !elevator.TryDepart(
                door, boardingZone, floor.doorwayZone, playerBody))
        {
            yield return door.Reopen();
            busy = false;
            yield break;
        }

        while (elevator.IsMoving)
            yield return null;

        busy = false;
    }
}