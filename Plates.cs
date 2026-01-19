using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem; // ✅ NEW INPUT SYSTEM

public class Plates : MonoBehaviour
{
    [Header("Plates")]
    public List<GameObject> plates = new List<GameObject>();

    [Header("Result Sprite")]
    public Sprite plainPlateSprite;

    [Header("Resize After Flip")]
    public Vector3 finalScale = new Vector3(0.3405195f, 0.3405195f, 0.3405195f);

    private GameObject currentPlate;
    private Vector3 offset;
    private bool isDragging = false;

    void Update()
    {
        HandleDrag();
        HandleClick();
    }

    // =========================
    // SIDEWAYS DRAG (LEFT–RIGHT)
    // =========================
    void HandleDrag()
    {
        if (!isDragging || currentPlate == null) return;

        Vector3 mouseWorld = GetMouseWorldPosition();

        currentPlate.transform.position = new Vector3(
            mouseWorld.x + offset.x,
            currentPlate.transform.position.y,
            currentPlate.transform.position.z
        );
    }

    // =========================
    // CLICK HANDLING (NEW INPUT)
    // =========================
    void HandleClick()
    {
        if (Mouse.current == null) return;

        // Mouse pressed
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            RaycastHit2D hit = Physics2D.Raycast(
                GetMouseWorldPosition(),
                Vector2.zero
            );

            if (hit.collider == null) return;

            GameObject hitObj = hit.collider.gameObject;

            // Start drag if plate
            if (plates.Contains(hitObj))
            {
                currentPlate = hitObj;
                isDragging = true;
                offset = currentPlate.transform.position - GetMouseWorldPosition();
            }

            // Flip ONLY if BoxCollider was clicked
            BoxCollider2D box = hit.collider as BoxCollider2D;
            if (box != null && plates.Contains(box.gameObject))
            {
                FlipPlate(box.gameObject);
            }
        }

        // Mouse released
        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            isDragging = false;
            currentPlate = null;
        }
    }

    // =========================
    // FLIP LOGIC
    // =========================
    void FlipPlate(GameObject plate)
    {
        SpriteRenderer sr = plate.GetComponent<SpriteRenderer>();
        if (sr == null) return;

        // Change sprite
        sr.sprite = plainPlateSprite;

        // Resize
        plate.transform.localScale = finalScale;

        // Reset CircleCollider2D
        CircleCollider2D circle = plate.GetComponent<CircleCollider2D>();
        if (circle != null)
        {
            Destroy(circle);
            plate.AddComponent<CircleCollider2D>();
        }

        // Remove BoxCollider2D
        BoxCollider2D box = plate.GetComponent<BoxCollider2D>();
        if (box != null)
        {
            Destroy(box);
        }
    }

    // =========================
    // UTIL
    // =========================
    Vector3 GetMouseWorldPosition()
    {
        Vector3 screenPos = Mouse.current.position.ReadValue();
        screenPos.z = Mathf.Abs(Camera.main.transform.position.z);
        return Camera.main.ScreenToWorldPoint(screenPos);
    }
}
