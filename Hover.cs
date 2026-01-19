using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class Hover : MonoBehaviour
{
    [Header("Interactables")]
    [SerializeField] private List<SpriteRenderer> interactables = new List<SpriteRenderer>();

    [Header("Colors")]
    [SerializeField] private float colorSpeed = 8f;
    private Color defaultColor = new Color(209f / 255f, 209f / 255f, 209f / 255f, 1f); // D1D1D1
    private Color hoverColor   = Color.white;                                         // FFFFFF
    private Color clickColor   = new Color(207f / 255f, 186f / 255f, 165f / 255f, 1f); // CFBAA5

    private SpriteRenderer currentHover;
    private SpriteRenderer currentClick;

    void Awake()
    {
        foreach (SpriteRenderer sr in interactables)
        {
            if (sr != null)
                sr.color = defaultColor;
        }
    }

    void Update()
    {
        HandleHover();
        HandleClick();
    }

    private void HandleHover()
    {
        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(mouseScreenPos);
        worldPos.z = 0f;

        Collider2D hit = Physics2D.OverlapPoint(worldPos);
        SpriteRenderer hitRenderer = null;

        if (hit != null)
        {
            hitRenderer = hit.GetComponent<SpriteRenderer>();
            if (!interactables.Contains(hitRenderer))
                hitRenderer = null;
        }

        currentHover = hitRenderer;

        foreach (SpriteRenderer sr in interactables)
        {
            if (sr == null) continue;

            if (sr == currentClick)
                sr.color = Color.Lerp(sr.color, clickColor, Time.deltaTime * colorSpeed);
            else if (sr == currentHover)
                sr.color = Color.Lerp(sr.color, hoverColor, Time.deltaTime * colorSpeed);
            else
                sr.color = Color.Lerp(sr.color, defaultColor, Time.deltaTime * colorSpeed);
        }
    }

    private void HandleClick()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame && currentHover != null)
        {
            currentClick = currentHover; // Set clicked color
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            currentClick = null; // Reset to hover/default
        }
    }

    public void SetInteractablesEnabled(bool enabled)
    {
        foreach (SpriteRenderer sr in interactables)
        {
            if (sr == null) continue;

            BoxCollider2D col = sr.GetComponent<BoxCollider2D>();
            if (col != null)
                col.enabled = enabled;
        }
    }

    public void SetInteractablesActive(bool active)
    {
        foreach (SpriteRenderer sr in interactables)
        {
            if (sr != null)
                sr.gameObject.SetActive(active);
        }
    }
}
