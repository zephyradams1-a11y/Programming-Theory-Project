using UnityEngine;

// INHERITANCE
public class Cube : Shape
{
    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    // POLYMORPHISM
    protected override void PerformAction(float t)
    {
        transform.position = startPosition
            + Vector3.up * (6f * t * (1f - t));
    }
}