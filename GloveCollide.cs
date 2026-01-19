using UnityEngine;

public class GloveCollide : MonoBehaviour
{
    [Header("Glove References")]
    public GameObject Glove1;
    public GameObject Glove2;
    public SpriteRenderer Glove3;
    public GameObject Glove4;

    [Header("Result")]
    public Sprite GloveFragments;

    [Header("Activate Inventory / Item")]
    public GameObject GloveInventoryGO;
    public GameObject GloveItemGO;

    // --- Shared touch tracking ---
    private static bool g1_g2, g1_g3;
    private static bool g2_g1, g2_g3;
    private static bool g3_g1, g3_g2, g3_g4;
    private static bool g4_g3;

    private static bool hasTriggered = false;

    // --- Drag variables ---
    private Vector3 offset;
    private bool isDragging = false;

    private void Update()
    {
        HandleDrag();
        CheckDestroyedGloves(); // ✅ NEW
    }

    // ===========================
    // Drag Logic
    // ===========================
    private void HandleDrag()
    {
        if (!isDragging) return;

        Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        transform.position = new Vector3(mouseWorld.x, mouseWorld.y, transform.position.z) + offset;
    }

    private void OnMouseDown()
    {
        isDragging = true;
        Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        offset = transform.position - new Vector3(mouseWorld.x, mouseWorld.y, transform.position.z);
    }

    private void OnMouseUp()
    {
        isDragging = false;
    }

    // ===========================
    // Trigger Logic
    // ===========================
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasTriggered) return;

        if (gameObject == Glove1)
        {
            if (other.gameObject == Glove2) g1_g2 = true;
            if (other.gameObject == Glove3.gameObject) g1_g3 = true;
        }

        if (gameObject == Glove2)
        {
            if (other.gameObject == Glove1) g2_g1 = true;
            if (other.gameObject == Glove3.gameObject) g2_g3 = true;
        }

        if (gameObject == Glove3.gameObject)
        {
            if (other.gameObject == Glove1) g3_g1 = true;
            if (other.gameObject == Glove2) g3_g2 = true;
            if (other.gameObject == Glove4) g3_g4 = true;
        }

        if (gameObject == Glove4)
        {
            if (other.gameObject == Glove3.gameObject) g4_g3 = true;
        }

        CheckCondition();
    }

    // ===========================
    // Condition-based trigger
    // ===========================
    private void CheckCondition()
    {
        if (hasTriggered) return;

        if (g1_g2 && g1_g3 &&
            g2_g1 && g2_g3 &&
            g3_g1 && g3_g2 && g3_g4 &&
            g4_g3)
        {
            FinalizeGlove();
        }
    }

    // ===========================
    // UPDATE SAFETY CHECK
    // ===========================
    private void CheckDestroyedGloves()
    {
        if (hasTriggered) return;

        if (Glove1 == null && Glove2 == null && Glove4 == null)
        {
            FinalizeGlove();
        }
    }

    // ===========================
    // FINALIZATION (shared)
    // ===========================
    private void FinalizeGlove()
    {
        hasTriggered = true;

        // Activate inventory objects
        if (GloveInventoryGO != null && !GloveInventoryGO.activeSelf)
            GloveInventoryGO.SetActive(true);

        if (GloveItemGO != null && !GloveItemGO.activeSelf)
            GloveItemGO.SetActive(true);

        // Destroy remaining gloves
        if (Glove1 != null) Destroy(Glove1);
        if (Glove2 != null) Destroy(Glove2);
        if (Glove4 != null) Destroy(Glove4);

        // Change Glove3 sprite
        if (Glove3 != null && GloveFragments != null)
            Glove3.sprite = GloveFragments;

        // Reset collider
        PolygonCollider2D poly = Glove3.GetComponent<PolygonCollider2D>();
        if (poly != null)
        {
            Destroy(poly);
            Glove3.gameObject.AddComponent<PolygonCollider2D>();
        }

        // Remove Rigidbody2D
        Rigidbody2D rb = Glove3.GetComponent<Rigidbody2D>();
        if (rb != null)
            Destroy(rb);

        // Remove this script from Glove3
        GloveCollide script = Glove3.GetComponent<GloveCollide>();
        if (script != null)
            Destroy(script);
    }
}
