using UnityEngine;

public class Capsule : Shape
{
    private Quaternion startRotation;

    void Start()
    {
        startRotation = transform.rotation;
    }

    protected override void PerformAction(float t)
    {
        transform.rotation = startRotation
            * Quaternion.Euler(0, 0, 360f * t);
    }
}