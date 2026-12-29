using UnityEngine;

public class Sphere : Shape
{
    private Vector3 startSize;
    private Vector3 startPosition;

    void Start()
    {
        startSize = transform.localScale;
        startPosition = transform.position;
    }

    protected override void PerformAction(float t)
    {
        float growth = 2f * t * (1f - t);

        transform.localScale = startSize * (1f + growth);

        transform.position = startPosition
            + Vector3.up * (startSize.y * growth / 2f);
    }
}
