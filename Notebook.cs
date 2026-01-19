using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Notebook : MonoBehaviour
{
    [Header("Inventory Notebook (Button)")]
    public SpriteRenderer notebookInventory;

    [Header("Notebook UI")]
    public GameObject NotebookPanel;
    public GameObject notebookCloseButton;
    public GameObject content;

    [Header("Page Buttons")]
    public GameObject nextPage;
    public GameObject previousPage;

    [Header("Pages")]
    public SpriteRenderer pageRenderer;
    public List<Sprite> Pages = new List<Sprite>();
    private int currentPage = 0;

    [Header("Notebook Clues (UI)")]
    public GameObject riddle;
    public GameObject StickyNotes;
    public GameObject heartCard;
    public GameObject spadeCard;

    [Header("World Items")]
    public GameObject riddleItem;
    public GameObject stickyNotesItem;
    public GameObject heartItem;
    public GameObject spadeItem;
    public GameObject bloodSpray;
    public GameObject footprints;

    [Header("Information Text")]
    public Text information;
    public Text obtained;

    private List<string> informationLines = new List<string>();
    private Coroutine obtainedRoutine;

    private const string OBTAINED_TEXT = "You've obtained Notebook Information.";

    private void Start()
    {
        NotebookPanel.SetActive(false);
        content.SetActive(false);

        riddle.SetActive(false);
        StickyNotes.SetActive(false);
        heartCard.SetActive(false);
        spadeCard.SetActive(false);

        information.text = "";
        obtained.gameObject.SetActive(false);

        if (Pages.Count > 0)
            pageRenderer.sprite = Pages[0];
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

        // OPEN NOTEBOOK
        if (clicked == notebookInventory.gameObject)
        {
            OpenNotebook();
            return;
        }

        // CLOSE NOTEBOOK
        if (clicked == notebookCloseButton)
        {
            CloseNotebook();
            return;
        }

        // PAGE CONTROLS
        if (clicked == nextPage && currentPage < Pages.Count - 1)
        {
            currentPage++;
            UpdatePageUI();
            return;
        }

        if (clicked == previousPage && currentPage > 0)
        {
            currentPage--;
            UpdatePageUI();
            return;
        }

        // WORLD ITEMS → NOTEBOOK
        if (clicked == riddleItem) UnlockClue(riddle, riddleItem);
        if (clicked == stickyNotesItem) UnlockClue(StickyNotes, stickyNotesItem);
        if (clicked == heartItem) UnlockClue(heartCard, heartItem);
        if (clicked == spadeItem) UnlockClue(spadeCard, spadeItem);

        if (clicked == bloodSpray)
        {
            AddInformation("► The bloodspray is uneven, the killer must be smaller than the victim.");
            ShowObtainedText();
            Destroy(bloodSpray);
        }

        if (clicked == footprints)
        {
            AddInformation("► The Killer has small feet.");
            ShowObtainedText();
            Destroy(footprints);
        }
    }

    // =============================
    // NOTEBOOK CONTROL
    // =============================
    private void OpenNotebook()
    {
        NotebookPanel.SetActive(true);
        currentPage = 0;
        UpdatePageUI();
    }

    private void CloseNotebook()
    {
        NotebookPanel.SetActive(false);
        currentPage = 0;
        UpdatePageUI();
    }

    // =============================
    // PAGE LOGIC
    // =============================
    private void UpdatePageUI()
    {
        if (Pages.Count == 0) return;

        pageRenderer.sprite = Pages[currentPage];
        previousPage.SetActive(currentPage != 0);
        nextPage.SetActive(currentPage != Pages.Count - 1);

        content.SetActive(currentPage != 0);
    }

    // =============================
    // CLUE UNLOCKING
    // =============================
    private void UnlockClue(GameObject notebookClue, GameObject worldItem)
    {
        notebookClue.SetActive(true);
        ShowObtainedText();
        Destroy(worldItem);
    }

    // =============================
    // INFORMATION TEXT
    // =============================
    private void AddInformation(string line)
    {
        if (informationLines.Contains(line)) return;

        informationLines.Add(line);
        RefreshInformationText();
    }

    private void RefreshInformationText()
    {
        information.text = "";
        foreach (string line in informationLines)
            information.text += line + "\n";
    }

    // =============================
    // OBTAINED TEXT FADE (LIKE INVENTORY)
    // =============================
    private void ShowObtainedText()
    {
        if (obtainedRoutine != null)
            StopCoroutine(obtainedRoutine);

        obtainedRoutine = StartCoroutine(FadeObtainedText());
    }

    private IEnumerator FadeObtainedText()
    {
        obtained.text = OBTAINED_TEXT;
        obtained.gameObject.SetActive(true);

        Color c = obtained.color;
        c.a = 0;
        obtained.color = c;

        float t = 0f;

        // Fade in
        while (t < 0.3f)
        {
            t += Time.deltaTime;
            c.a = t / 0.3f;
            obtained.color = c;
            yield return null;
        }

        yield return new WaitForSeconds(0.2f);

        // Fade out
        t = 0f;
        while (t < 0.3f)
        {
            t += Time.deltaTime;
            c.a = 1 - (t / 0.3f);
            obtained.color = c;
            yield return null;
        }

        obtained.gameObject.SetActive(false);
    }
}
