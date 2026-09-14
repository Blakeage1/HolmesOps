using UnityEngine;

public class ElevatorUnlockTrigger : MonoBehaviour
{
    [SerializeField] private RocketElevatorController elevator;

    [Tooltip("Use the visible floor number: 1, 2 or 3.")]
    [SerializeField] private int floorNumber = 1;

    private bool hasActivated;

    private void OnTriggerEnter(Collider other)
    {
        if (hasActivated)
            return;

        Character player = other.GetComponentInParent<Character>();

        if (player == null)
            return;

        if (elevator.UnlockFromFloor(floorNumber))
        {
            hasActivated = true;
            Debug.Log($"Floor {floorNumber} completion trigger activated.");
        }
    }
}