using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Prosecute : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject ProsecuteButton;
    public GameObject ProsecutePanel;
    public GameObject Yes;
    public GameObject No;

    public GameObject ProsecuteYes;
    public GameObject ProsecuteNo;

    public GameObject GameplayObject;
    public List<GameObject> Scripts;
    public GameObject SuspectPanel;
    public GameObject BackButton;
    public GameObject EndingPanel;

    [Header("Suspect Selection")]
    public List<GameObject> SuspectBoard;
    public List<Sprite> SuspectBackground;
    public SpriteRenderer Background;

    private int chosenSuspectIndex = -1;

    // ✅ PUBLIC READ-ONLY ACCESS
    public int ChosenSuspectIndex => chosenSuspectIndex;

    [Header("References")]
    public BackgroundHandler backgroundHandler;
    public Ending endingScript;
    public GameObject doors;

    void Start()
    {
        ProsecuteButton.SetActive(false);
        ProsecutePanel.SetActive(false);
        SuspectPanel.SetActive(false);
        EndingPanel.SetActive(false);
        ProsecuteYes.SetActive(false);
        ProsecuteNo.SetActive(false);
    }

    void Update()
    {
        HandleClicks();
        ProsecuteButtonVisibility();
    }

    // ================= VISIBILITY =================
    public void ProsecuteButtonVisibility()
    {
        if (endingScript.clueCount > 0 || endingScript.secretCount > 0)
            ProsecuteButton.SetActive(true);
        else
            ProsecuteButton.SetActive(false);
    }

    // ================= INPUT =================
    private void HandleClicks()
    {
        if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame)
            return;

        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);
        if (hit.collider == null) return;

        GameObject clicked = hit.collider.gameObject;

        if (clicked == ProsecuteButton)
        {
            OpenProsecutePanel();
            return;
        }

        if (clicked == Yes)
        {
            OpenSuspectPanel();
            return;
        }

        if (clicked == No)
        {
            ReturnToGameplay();
            return;
        }

        for (int i = 0; i < SuspectBoard.Count; i++)
        {
            if (clicked == SuspectBoard[i])
            {
                SelectSuspect(i);
                ProsecuteYes.SetActive(true);
                ProsecuteNo.SetActive(true);

                foreach (GameObject obj in SuspectBoard)
                    obj.SetActive(false);

                return;
            }
        }

        if (clicked == ProsecuteYes)
        {
            GoToEnding();
            endingScript.TriggerEnding();
            return;
        }

        if (clicked == ProsecuteNo)
        {
            ResetSuspectBackground();
            ProsecuteYes.SetActive(false);
            ProsecuteNo.SetActive(false);

            foreach (GameObject obj in SuspectBoard)
                obj.SetActive(true);

            return;
        }

        if (clicked == BackButton)
        {
            HardReset();
        }
    }

    // ================= FLOW =================
    private void OpenProsecutePanel()
    {
        foreach (GameObject obj in Scripts)
            obj.SetActive(false);

        ProsecutePanel.SetActive(true);
        doors.SetActive(false);
    }

    private void OpenSuspectPanel()
    {
        ProsecutePanel.SetActive(false);
        SuspectPanel.SetActive(true);

        GameplayObject.SetActive(false);
        SetScriptsActive(false);

        ResetSuspectBackground();
        doors.SetActive(false);
    }

    private void SelectSuspect(int index)
    {
        chosenSuspectIndex = index;
        Background.sprite = SuspectBackground[index];
    }

    private void ResetSuspectBackground()
    {
        chosenSuspectIndex = -1;
        Background.sprite = SuspectBackground[4];
    }

    private void GoToEnding()
    {
        EndingPanel.SetActive(true);

        ProsecuteYes.SetActive(false);
        ProsecuteNo.SetActive(false);
        ProsecutePanel.SetActive(false);
        SuspectPanel.SetActive(false);

        GameplayObject.SetActive(false);
        SetScriptsActive(false);
        doors.SetActive(false);
    }

    private void ReturnToGameplay()
    {
        GameplayObject.SetActive(true);
        SetScriptsActive(true);

        ProsecutePanel.SetActive(false);
        SuspectPanel.SetActive(false);
        ProsecuteYes.SetActive(false);
        ProsecuteNo.SetActive(false);
        EndingPanel.SetActive(false);

        backgroundHandler.SetBackground(0);
        doors.SetActive(true);
    }

    private void HardReset()
    {
        GameplayObject.SetActive(true);
        SetScriptsActive(true);

        ProsecutePanel.SetActive(false);
        SuspectPanel.SetActive(false);
        ProsecuteYes.SetActive(false);
        ProsecuteNo.SetActive(false);
        EndingPanel.SetActive(false);

        ResetSuspectBackground();
        backgroundHandler.SetBackground(0);
        doors.SetActive(true);
    }

    // ================= HELPERS =================
    private void SetScriptsActive(bool state)
    {
        foreach (GameObject obj in Scripts)
            if (obj != null)
                obj.SetActive(state);
    }
}
