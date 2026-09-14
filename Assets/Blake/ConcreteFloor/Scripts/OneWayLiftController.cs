using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class OneWayLiftController : MonoBehaviour
{
    [SerializeField] private Transform destination;
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float stoppingDistance = 0.01f;
    [SerializeField] private bool startsUnlocked;

    private Rigidbody liftBody;
    private bool isUnlocked;
    private bool isMoving;
    private bool hasCompleted;

    public bool IsUnlocked => isUnlocked;
    public bool IsMoving => isMoving;
    public bool HasCompleted => hasCompleted;

    private void Awake()
    {
        liftBody = GetComponent<Rigidbody>();
        isUnlocked = startsUnlocked;
    }

    public void Unlock()
    {
        if (hasCompleted)
            return;

        isUnlocked = true;
        Debug.Log($"{name} unlocked.");
    }

    public bool BeginMove()
    {
        if (!isUnlocked || isMoving || hasCompleted || destination == null)
            return false;

        isUnlocked = false;
        isMoving = true;
        StartCoroutine(MoveRoutine());

        return true;
    }

    private IEnumerator MoveRoutine()
    {
        Vector3 targetPosition = destination.position;

        while ((liftBody.position - targetPosition).sqrMagnitude >
               stoppingDistance * stoppingDistance)
        {
            Vector3 nextPosition = Vector3.MoveTowards(
                liftBody.position,
                targetPosition,
                moveSpeed * Time.fixedDeltaTime
            );

            liftBody.MovePosition(nextPosition);
            yield return new WaitForFixedUpdate();
        }

        liftBody.MovePosition(targetPosition);
        yield return new WaitForFixedUpdate();

        isMoving = false;
        hasCompleted = true;

        Debug.Log($"{name} reached its destination.");
    }
}