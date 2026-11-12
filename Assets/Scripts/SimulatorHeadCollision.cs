using UnityEngine;

public class SimulatorHeadCollision : MonoBehaviour
{
    //CREATED BY GEMINI
    public Transform xrOrigin;
    public float headRadius = 0.25f;
    public LayerMask collisionLayers = ~0; // Collides with all layers by default

    private void LateUpdate()
    {
        if (xrOrigin == null) return;

        // Check if the HMD sphere overlaps any solid colliders
        Collider[] hits = Physics.OverlapSphere(transform.position, headRadius, collisionLayers, QueryTriggerInteraction.Ignore);

        foreach (Collider hit in hits)
        {
            // Ignore any colliders attached to the VR rig itself
            if (hit.transform.IsChildOf(xrOrigin)) continue;

            // Compute the minimum vector needed to push the camera out of the wall
            if (Physics.ComputePenetration(
                GetComponent<Collider>(), transform.position, transform.rotation,
                hit, hit.transform.position, hit.transform.rotation,
                out Vector3 direction, out float distance))
            {
                // Push the XR Origin back horizontally so you can't walk through the wall
                Vector3 pushBack = new Vector3(direction.x, 0f, direction.z) * distance;
                xrOrigin.position += pushBack;
            }
        }
    }
}