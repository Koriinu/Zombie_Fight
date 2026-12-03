using System.Collections.Generic;
using UnityEngine;

public class RangeSensor : MonoBehaviour
{
    public List<Collider> overlaps = new List<Collider>();

    void OnTriggerEnter(Collider other)
    {
        if (!overlaps.Contains(other))
        {
            overlaps.Add(other);
        }
    }

    void OnTriggerExit(Collider other)
    {
        overlaps.Remove(other);
    }

    void OnDisable()
    {
        overlaps.Clear();
    }
}
