using System.Collections.Generic;
using UnityEngine;

public class Sight : MonoBehaviour
{
    [SerializeField] RangeSensor farRange;
    [SerializeField] Transform eye;
    [SerializeField, Range(1f, 360f)]
    float viewAngle = 90f;
    [SerializeField, Min(0.01f)]
    float maxDistance = 10f;
    [SerializeField] LayerMask sightMask;

    public List<Collider> seenColliders = new List<Collider>();

    void Awake()
    {
        if (farRange == null || eye == null)
        {
            Debug.LogError("Assign the far range sensor and eye Transform.", this);
            enabled = false;
        }
    }

    void Update()
    {
        seenColliders.Clear();

        // Phase 1: use the colliders currently inside the range sensor.
        foreach (Collider candidate in farRange.overlaps)
        {
            if (candidate == null || !candidate.enabled ||
                !candidate.gameObject.activeInHierarchy)
                continue;

            Vector3 offset = candidate.bounds.center - eye.position;
            float distance = offset.magnitude;

            // Phase 2: ignore candidates beyond the sight distance.
            if (distance <= 0f || distance > maxDistance)
                continue;

            Vector3 direction = offset / distance;

            // Phase 3: ignore candidates outside the view angle.
            if (Vector3.Angle(eye.forward, direction) > viewAngle * 0.5f)
                continue;

            // Phase 4: only the first raycast hit can be seen.
            bool canSee = Physics.Raycast(eye.position, direction,
                out RaycastHit hit, distance, sightMask,
                QueryTriggerInteraction.Ignore) &&
                hit.collider.gameObject == candidate.gameObject;

            Debug.DrawRay(eye.position, direction * distance,
                canSee ? Color.green : Color.red);

            // If a raycast hit, add it to the list.
            if (canSee == true)
            {
                seenColliders.Add(candidate);
            }   
        }
    }
}
