using System.Collections;
using UnityEngine;

public interface IElevatorDoor
{
    bool IsOpen { get; }
    bool IsClosed { get; }

    IEnumerator CloseSafely(
        ElevatorSafetyZone boardingZone,
        ElevatorSafetyZone doorwayZone,
        Collider playerBody);

    IEnumerator Reopen();
}