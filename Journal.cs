using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class Journal : MonoBehaviour
{
    [Header("Journal Identification")]
    public Sprite journalSprite;                  // Journal.png

    [Header("Journal UI")]
    public GameObject JournalPanel;               // Journal POV (parent)
    public SpriteRenderer pageRenderer;           // Where pages are shown
    public GameObject journalCloseButton;         // Close button
    public GameObject secretClue1;                // Secret clue revealed on last page

    [Header("Page Buttons")]
    public GameObject NextPage;                   // Sprite + BoxCollider2D
    public GameObject PreviousPage;               // Sprite + BoxCollider2D

    [Header("Pages")]
    public List<Sprite> Pages = new List<Sprite>();

    [Header("Inventory Slots")]
    public List<SpriteRenderer> clueSlots = new List<SpriteRenderer>();

    private int currentPage = 0;

    private void Start()
    {
        JournalPanel.SetActive(false);
        secretClue1.SetActive(false); // initially hidden
        UpdatePageUI();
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
        // INVENTORY SLOT → OPEN JOURNAL
        // =============================
        foreach (SpriteRenderer slot in clueSlots)
        {
            if (slot != null &&
                clicked == slot.gameObject &&
                slot.sprite == journalSprite)
            {
                OpenJournal();
                return;
            }
        }

        // =============================
        // NEXT PAGE
        // =============================
        if (clicked == NextPage && currentPage < Pages.Count - 1)
        {
            currentPage++;
            UpdatePageUI();
            return;
        }

        // =============================
        // PREVIOUS PAGE
        // =============================
        if (clicked == PreviousPage && currentPage > 0)
        {
            currentPage--;
            UpdatePageUI();
            return;
        }

        // =============================
        // CLOSE JOURNAL
        // =============================
        if (clicked == journalCloseButton)
        {
            CloseJournal();
            return;
        }
    }

    // =============================
    // JOURNAL CONTROL
    // =============================
    private void OpenJournal()
    {
        JournalPanel.SetActive(true);
        currentPage = 0;
        UpdatePageUI();
    }

    public void CloseJournal()
    {
        JournalPanel.SetActive(false);
    }

    // =============================
    // PAGE LOGIC
    // =============================
    private void UpdatePageUI()
    {
        if (Pages.Count == 0) return;

        pageRenderer.sprite = Pages[currentPage];

        // Previous Page Logic
        PreviousPage.SetActive(currentPage != 0);

        // Next Page Logic
        NextPage.SetActive(currentPage != Pages.Count - 1);

        // Secret Clue Logic
        secretClue1.SetActive(currentPage == Pages.Count - 1);
    }
}
