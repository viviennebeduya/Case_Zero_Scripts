using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class Cellphone : MonoBehaviour
{
    [Header("Phone Identification")]
    public Sprite phoneSprite; // inventory sprite

    [Header("Phone UI")]
    public GameObject PhonePanel;
    public GameObject phoneCloseButton;

    [Header("Phone Screen")]
    public SpriteRenderer CellphoneItem;
    public Sprite PhoneUnlocked;

    [Header("Inventory Slots")]
    public List<SpriteRenderer> inventorySlots = new List<SpriteRenderer>();

    [Header("Number Pad")]
    public List<GameObject> numberpadKeys = new List<GameObject>(); // 0–9 keys

    private string currentInput = "";
    private const string PASSCODE = "0125";
    private bool isUnlocked = false;
    private bool isVibrating = false;

    private void Start()
    {
        PhonePanel.SetActive(false);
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
        // INVENTORY SLOT → OPEN PHONE
        // (Journal-style logic)
        // =============================
        foreach (SpriteRenderer slot in inventorySlots)
        {
            if (slot != null &&
                clicked == slot.gameObject &&
                slot.sprite == phoneSprite)
            {
                OpenPhone();
                return;
            }
        }

        // =============================
        // CLOSE PHONE
        // =============================
        if (clicked == phoneCloseButton)
        {
            ClosePhone();
            return;
        }

        // =============================
        // NUMBER PAD INPUT
        // =============================
        if (!isUnlocked && !isVibrating)
        {
            foreach (GameObject key in numberpadKeys)
            {
                if (clicked == key)
                {
                    currentInput += key.name; // key names MUST be 0–9
                    CheckCode();
                    return;
                }
            }
        }
    }

    // =============================
    // PHONE CONTROL (Journal-style)
    // =============================
    private void OpenPhone()
    {
        PhonePanel.SetActive(true);
        currentInput = "";
    }

    private void ClosePhone()
    {
        PhonePanel.SetActive(false);
    }

    // =============================
    // PASSCODE CHECK
    // =============================
    private void CheckCode()
    {
        if (currentInput.Length < PASSCODE.Length)
            return;

        if (currentInput == PASSCODE)
        {
            UnlockPhone();
        }
        else
        {
            currentInput = "";
            StartCoroutine(VibratePhone());
        }
    }

    // =============================
    // UNLOCK LOGIC
    // =============================
    private void UnlockPhone()
    {
        isUnlocked = true;
        CellphoneItem.sprite = PhoneUnlocked;
    }

    // =============================
    // VIBRATION ANIMATION
    // =============================
    private IEnumerator VibratePhone()
    {
        isVibrating = true;

        float duration = 0.9f;
        float elapsed = 0f;
        float angle = 8f;

        Quaternion originalRotation = CellphoneItem.transform.rotation;

        while (elapsed < duration)
        {
            float z = Mathf.Sin(elapsed * 40f) * angle;
            CellphoneItem.transform.rotation = Quaternion.Euler(0, 0, z);

            elapsed += Time.deltaTime;
            yield return null;
        }

        CellphoneItem.transform.rotation = originalRotation;
        isVibrating = false;
    }
}
