using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class GloveInventory : MonoBehaviour
{
    [Header("References")]
    public GloveItem gloveItem;         // Reference to GloveItem.cs
    public GloveCollide gloveCollide;   // Reference to GloveCollide.cs
    public GameObject glove3;           // The glove3 object to click

    [Header("Inventory Slots")]
    public List<SpriteRenderer> slots = new List<SpriteRenderer>(); // Slots for glove fragments
    public Sprite gloveFragments;       // Sprite to assign when collected

    [Header("Pickup Text")]
    public Text itemName;               // Optional text to show pickups

    private Coroutine textRoutine;

    void Start()
    {
        // Hide pickup text initially
        if (itemName != null)
            itemName.gameObject.SetActive(false);

        // Initial check for missing GloveCollide
        CheckGloveCollide();
    }

    void Update()
    {
        HandleClick();
        CheckGloveCollide(); // Continuously check if gloveCollide is gone
    }

    // =============================
    // CLICK HANDLING
    // =============================
    private void HandleClick()
    {
        if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame)
            return;

        Vector2 pos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Collider2D hit = Physics2D.OverlapPoint(pos);
        if (!hit) return;

        GameObject clicked = hit.gameObject;

        // Click glove3
        if (clicked == glove3)
        {
            PickGlove();
        }
    }

    // =============================
    // PICKUP LOGIC
    // =============================
    private void PickGlove()
    {
        if (glove3 == null) return;

        // Loop through all slots and place gloveFragments in the first empty one
        foreach (SpriteRenderer slot in slots)
        {
            if (slot != null && slot.sprite == null)
            {
                slot.sprite = gloveFragments;
                ShowPickupText("You've obtained a Glove Fragments.");
                break; // Stop after placing in first empty slot
            }
        }

        // Destroy glove3 after adding to inventory
        Destroy(glove3);
        glove3 = null;
    }

    // =============================
    // CHECK GLOVE COLLIDE
    // =============================
    private void CheckGloveCollide()
    {
        if (gloveCollide == null && gloveItem != null && !gloveItem.gameObject.activeSelf)
        {
            gloveItem.gameObject.SetActive(true);
        }
    }

    // =============================
    // PICKUP TEXT FADE
    // =============================
    private void ShowPickupText(string msg)
    {
        if (itemName == null) return;

        if (textRoutine != null)
            StopCoroutine(textRoutine);

        textRoutine = StartCoroutine(FadeText(msg));
    }

    private IEnumerator FadeText(string msg)
    {
        itemName.text = msg;
        itemName.gameObject.SetActive(true);

        Color c = itemName.color;
        c.a = 0;
        itemName.color = c;

        float t = 0f;

        while (t < 0.3f)
        {
            t += Time.deltaTime;
            c.a = t / 0.3f;
            itemName.color = c;
            yield return null;
        }

        yield return new WaitForSeconds(0.2f);

        t = 0f;
        while (t < 0.3f)
        {
            t += Time.deltaTime;
            c.a = 1 - (t / 0.3f);
            itemName.color = c;
            yield return null;
        }

        itemName.gameObject.SetActive(false);
    }
}
