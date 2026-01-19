using UnityEngine;
using UnityEngine.InputSystem;

public class ExitManager : MonoBehaviour
{
    [Header("Exit System")]
    [SerializeField] private GameObject exitCanvas;   // Exit panel (parent)
    [SerializeField] private GameObject exitButton;   // Sprite with BoxCollider2D
    [SerializeField] private GameObject yesButton;    // Sprite with BoxCollider2D
    [SerializeField] private GameObject noButton;     // Sprite with BoxCollider2D

    [Header("Global Script Handler")]
    public GameObject ScriptHandler; // Parent of ALL interaction scripts

    void Update()
    {
        HandleMouseClick();
        HandleScriptHandlerState();
    }

    // =============================
    // INPUT
    // =============================
    private void HandleMouseClick()
    {
        if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame)
            return;

        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Collider2D hit = Physics2D.OverlapPoint(mousePos);

        if (!hit) return;

        GameObject clicked = hit.gameObject;

        if (clicked == exitButton)
        {
            ShowExitPanel();
        }
        else if (clicked == yesButton)
        {
            ExitGame();
        }
        else if (clicked == noButton)
        {
            HideExitPanel();
        }
    }

    // =============================
    // EXIT PANEL
    // =============================
    private void ShowExitPanel()
    {
        if (exitCanvas)
            exitCanvas.SetActive(true);
    }

    private void HideExitPanel()
    {
        if (exitCanvas)
            exitCanvas.SetActive(false);
    }

    private void ExitGame()
    {
        Debug.Log("Exiting game...");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    // =============================
    // GLOBAL INTERACTION CONTROL
    // =============================
    private void HandleScriptHandlerState()
    {
        if (!ScriptHandler || !exitCanvas) return;

        // Exit active → disable everything
        ScriptHandler.SetActive(!exitCanvas.activeSelf);
    }
}
