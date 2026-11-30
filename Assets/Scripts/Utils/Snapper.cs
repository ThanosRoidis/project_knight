using UnityEngine;

public class Snapper : MonoBehaviour
{
    [SerializeField] private float snapDistance = 0.5f;
    [SerializeField] private Vector3 snapDirection = Vector3.down;
    [SerializeField] private GameObject snapOrigin;

    private Vector3 WorldDirection => transform.TransformDirection(snapDirection).normalized;

    private void Start()
    {
        Snap();
    }

    private void Snap()
    {
        if (snapOrigin == null)
        {
            return;
        }

        Vector3 origin = snapOrigin.transform.position;
        RaycastHit[] hits = Physics.RaycastAll(origin, WorldDirection, snapDistance);

        bool found = false;
        RaycastHit closest = default;
        float closestDistance = float.MaxValue;
        foreach (RaycastHit hit in hits)
        {
            if (hit.collider.transform.IsChildOf(transform))
            {
                continue;
            }

            if (hit.distance < closestDistance)
            {
                closestDistance = hit.distance;
                closest = hit;
                found = true;
            }
        }

        if (found)
        {
            transform.position += closest.point - origin;
        }
    }

    private void OnDrawGizmos()
    {
        if (snapOrigin == null)
        {
            return;
        }

        Vector3 origin = snapOrigin.transform.position;
        Vector3 end = origin + WorldDirection * snapDistance;
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(origin, end);
        Gizmos.DrawSphere(end, 0.02f);
    }

}
