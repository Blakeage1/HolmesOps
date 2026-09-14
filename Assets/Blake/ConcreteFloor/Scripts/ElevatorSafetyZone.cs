using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class ElevatorSafetyZone : MonoBehaviour
{
    private BoxCollider Zone => GetComponent<BoxCollider>();

    // Check the player's entire body, not just their centre.
    public bool ContainsFully(Collider body)
    {
        if (body == null || !Zone.enabled)
            return false;

        Bounds bodyBounds = body.bounds;
        Vector3 halfSize = Zone.size * 0.5f;

        for (int x = -1; x <= 1; x += 2)
        {
            for (int y = -1; y <= 1; y += 2)
            {
                for (int z = -1; z <= 1; z += 2)
                {
                    Vector3 corner = bodyBounds.center
                        + Vector3.Scale(
                            bodyBounds.extents,
                            new Vector3(x, y, z));

                    Vector3 localCorner =
                        transform.InverseTransformPoint(corner)
                        - Zone.center;

                    if (Mathf.Abs(localCorner.x) > halfSize.x ||
                        Mathf.Abs(localCorner.y) > halfSize.y ||
                        Mathf.Abs(localCorner.z) > halfSize.z)
                    {
                        return false;
                    }
                }
            }
        }

        return true;
    }

    // Detect players or zombies occupying this zone.
    public bool IsOccupied()
    {
        Vector3 scale = transform.lossyScale;
        scale = new Vector3(
            Mathf.Abs(scale.x),
            Mathf.Abs(scale.y),
            Mathf.Abs(scale.z));

        Vector3 halfSize = Vector3.Scale(
            Zone.size * 0.5f, scale);

        Collider[] hits = Physics.OverlapBox(
            transform.TransformPoint(Zone.center),
            halfSize,
            transform.rotation,
            ~0,
            QueryTriggerInteraction.Ignore);

        foreach (Collider hit in hits)
        {
            if (hit.GetComponentInParent<Character>() != null)
                return true;

            Enemy enemy = hit.GetComponentInParent<Enemy>();
            if (enemy != null && !enemy.IsDead())
                return true;

            Zombie zombie = hit.GetComponentInParent<Zombie>();
            if (zombie != null && !zombie.IsDead())
                return true;
        }

        return false;
    }
}