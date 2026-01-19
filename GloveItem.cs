using System.Collections.Generic;
using UnityEngine;

public class GloveItem : MonoBehaviour
{
    [Header("References")]
    public Hover hover;             // Reference to Hover.cs
    public Trashcan trashcan;       // Reference to Trashcan.cs
    public SpriteRenderer glove3;   // The Glove3 sprite object

    [Header("Glove Collide Dependencies")]
    public GloveCollide gloveCollide; // Reference to GloveCollide.cs (to track glove destruction)

    // This should be activated externally when Glove1, Glove2, and Glove4 are destroyed
    void OnEnable()
    {
        SetupGlove3();
    }

    private void SetupGlove3()
    {
        if (glove3 == null)
        {
            Debug.LogWarning("Glove3 reference is missing!");
            return;
        }

        // ===== 1. Remove last 4 elements from Trashcan.draggable =====
        if (trashcan != null)
        {
            int count = trashcan.draggable.Count;
            if (count >= 4)
            {
                trashcan.draggable.RemoveRange(count - 4, 4);
            }
        }

        // ===== 2. Add Glove3 to the last element in Hover.interactables =====
        if (hover != null)
        {
            if (!hover.InteractablesContains(glove3))
                hover.AddInteractable(glove3);
        }

        // ===== 3. Remove Rigidbody2D from Glove3 =====
        Rigidbody2D rb = glove3.GetComponent<Rigidbody2D>();
        if (rb != null) Destroy(rb);

        // ===== 4. Remove GloveCollide.cs from Glove3 =====
        GloveCollide script = glove3.GetComponent<GloveCollide>();
        if (script != null) Destroy(script);

        // ===== 5. Reset PolygonCollider2D from Glove3 =====
        PolygonCollider2D poly = glove3.GetComponent<PolygonCollider2D>();
        if (poly != null) Destroy(poly);
        glove3.gameObject.AddComponent<PolygonCollider2D>();
    }
}

// ===============================
// Extensions for Hover.cs Interactable Manipulation
// ===============================
public static class HoverExtensions
{
    public static void AddInteractable(this Hover hover, SpriteRenderer sr)
    {
        var listField = hover.GetType().GetField("interactables", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (listField != null)
        {
            var list = listField.GetValue(hover) as List<SpriteRenderer>;
            if (list != null && !list.Contains(sr))
                list.Add(sr);
        }
    }

    public static bool InteractablesContains(this Hover hover, SpriteRenderer sr)
    {
        var listField = hover.GetType().GetField("interactables", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (listField != null)
        {
            var list = listField.GetValue(hover) as List<SpriteRenderer>;
            if (list != null)
                return list.Contains(sr);
        }
        return false;
    }
}
