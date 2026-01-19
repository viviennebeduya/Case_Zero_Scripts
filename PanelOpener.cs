using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PanelOpener : MonoBehaviour
{
    [Header("Bathroom")]
    public GameObject trashcan;
    public GameObject trashBin;
    public GameObject trashcanCloseButton;

    [Header("Bedroom")]
    public GameObject vault;
    public GameObject vaultPOV;
    public GameObject vaultCloseButton;

    [Header("Kitchen")]
    public GameObject stackOfPlates;
    public GameObject stackedPlates;
    public GameObject platesCloseButton;

    private void Update()
    {
        HandleMouseClick();
    }

    private void HandleMouseClick()
    {
        if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame)
            return;

        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);

        if (hit.collider == null) return;

        GameObject clicked = hit.collider.gameObject;

        // -------------------
        // Bathroom
        // -------------------
        if (clicked == trashcan)
        {
            trashBin.SetActive(true);
            return;
        }
        else if (clicked == trashcanCloseButton)
        {
            trashBin.SetActive(false);
            return;
        }

        // -------------------
        // Bedroom
        // -------------------
        else if (clicked == vault)
        {
            vaultPOV.SetActive(true);
            return;
        }
        else if (clicked == vaultCloseButton)
        {
            vaultPOV.SetActive(false);
            return;
        }

        // -------------------
        // Kitchen
        // -------------------
        else if (clicked == stackOfPlates)
        {
            stackedPlates.SetActive(true);
            return;
        }
        else if (clicked == platesCloseButton)
        {
            stackedPlates.SetActive(false);
            return;
        }
    }
}
