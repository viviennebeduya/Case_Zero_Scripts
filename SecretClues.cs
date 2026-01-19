using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class SecretClues : MonoBehaviour
{
    [Header("Secret Clue Slots")]
    public List<SpriteRenderer> SecretClueSlots = new List<SpriteRenderer>(); // The 4 slots

    [Header("Letter UI")]
    public GameObject Letter;                // Letter panel to show
    public GameObject LetterCloseButton;     // Button to close letter

    private void Start()
    {
        Letter.SetActive(false); // Letter is hidden at start
    }

    private void Update()
    {
        HandleClick();
    }

    private void HandleClick()
    {
        if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame)
            return;

        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);

        if (!hit.collider) return;

        GameObject clicked = hit.collider.gameObject;

        // =============================
        // OPEN LETTER IF ALL CLUES FOUND
        // =============================
        if (AllCluesCollected())
        {
            foreach (SpriteRenderer slot in SecretClueSlots)
            {
                if (slot != null && clicked == slot.gameObject)
                {
                    Letter.SetActive(true);
                    return;
                }
            }
        }

        // =============================
        // CLOSE LETTER
        // =============================
        if (clicked == LetterCloseButton)
        {
            Letter.SetActive(false);
        }
    }

    // Check if all secret clue slots have sprites
    private bool AllCluesCollected()
    {
        foreach (SpriteRenderer slot in SecretClueSlots)
        {
            if (slot == null || slot.sprite == null)
                return false;
        }
        return true;
    }
}
