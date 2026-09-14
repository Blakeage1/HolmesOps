using UnityEngine;

public class ElevatorPressurePlate : MonoBehaviour
{
    [SerializeField] private RocketElevatorController elevator;

    private void OnTriggerEnter(Collider other)
    {
        Character player = other.GetComponentInParent<Character>();

        if (player == null)
            return;

        elevator.MoveToNextFloor();
    }
}