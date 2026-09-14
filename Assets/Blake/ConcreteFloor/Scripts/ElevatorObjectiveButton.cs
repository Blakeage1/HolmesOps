using UnityEngine;

public class ElevatorObjectiveButton : MonoBehaviour
{
    public RocketElevatorController elevator;
    public Renderer buttonRenderer;
    public int floorNumber = 2;

    [Header("Doors Opened By This Button")]
    public ElevatorLandingDoor[] doorsToOpen;

    private bool activated;
    private MaterialPropertyBlock colours;
    private Color previousColour;

    private void Start()
    {
        if (elevator == null || buttonRenderer == null)
        {
            Debug.LogError("Assign Elevator and Button Renderer.", this);
            enabled = false;
            return;
        }

        colours = new MaterialPropertyBlock();
        previousColour = Color.magenta;
        UpdateColour();
    }

    private bool Available()
    {
        return !activated &&
               !elevator.IsMoving &&
               elevator.CurrentFloor == floorNumber;
    }

    private void Update()
    {
        UpdateColour();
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
        if (!isActiveAndEnabled ||
            Time.timeScale <= 0f ||
            !Available())
        {
            return;
        }

        if (other.GetComponentInParent<Character>() == null)
            return;

        // Check assigned doors before consuming the objective.
        if (doorsToOpen != null)
        {
            foreach (ElevatorLandingDoor door in doorsToOpen)
            {
                if (door == null ||
                    !door.isActiveAndEnabled ||
                    door.doorHinge == null)
                {
                    return;
                }
            }
        }

        if (!elevator.UnlockFromFloor(floorNumber))
            return;

        activated = true;
        UpdateColour();

        if (doorsToOpen != null)
        {
            foreach (ElevatorLandingDoor door in doorsToOpen)
                door.OpenOnArrival();
        }

        Debug.Log(
            "Objective completed — doors activated and elevator unlocked.",
            this);
    }

    private void UpdateColour()
    {
        Color colour = activated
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
}