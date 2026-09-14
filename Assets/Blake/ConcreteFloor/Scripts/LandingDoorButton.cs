using UnityEngine;

public class LandingDoorButton : MonoBehaviour
{
    public RocketElevatorController elevator;
    public ElevatorLandingDoor landingDoor;
    public Renderer buttonRenderer;
    public int floorNumber = 2;

    private bool activated;
    private MaterialPropertyBlock colours;
    private Color previousColour;

    private void Start()
    {
        if (elevator == null ||
            landingDoor == null ||
            landingDoor.doorHinge == null ||
            buttonRenderer == null)
        {
            Debug.LogError("Assign all landing button references.", this);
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
               landingDoor.isActiveAndEnabled &&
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
        // Also works if the player is already touching the button
        // when the platform finishes arriving.
        TryActivate(other);
    }

    private void TryActivate(Collider other)
    {
        if (!enabled || !Available())
            return;

        if (other.GetComponentInParent<Character>() == null)
            return;

        activated = true;
        landingDoor.OpenOnArrival();
        UpdateColour();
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