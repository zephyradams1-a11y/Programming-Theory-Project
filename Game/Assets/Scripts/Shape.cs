using UnityEngine;
using UnityEngine.InputSystem;

public abstract class Shape : MonoBehaviour
{
    // ENCAPSULATION
    public bool IsAnimating { get; private set; }
    private float progress;

    protected void Update()
    {
        if (!IsAnimating && WasClicked())
        {
            progress = 0f;
            IsAnimating = true;
        }

        if (!IsAnimating) return;

        progress = Mathf.Min(1f, progress + Time.deltaTime * 1.5f);

        PerformAction(progress);

        if (progress >= 1f)
        {
            IsAnimating = false;
        }
    }

    // ABSTRACTION
    private bool WasClicked()
    {
        Mouse mouse = Mouse.current;

        if (mouse == null || !mouse.leftButton.wasPressedThisFrame)
            return false;

        Ray ray = Camera.main.ScreenPointToRay(mouse.position.ReadValue());

        return Physics.Raycast(ray, out RaycastHit hit)
            && hit.collider.gameObject == gameObject;
    }

    protected abstract void PerformAction(float t);
}