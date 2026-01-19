using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Inventory : MonoBehaviour
{
    [Header("Main UI Objects")]
    public GameObject Bag;
    public GameObject inventoryPanel;
    public GameObject InventoryCloseButton;
    public GameObject backButton;

    [Header("Background")]
    public SpriteRenderer backgroundRenderer;
    public Sprite frontViewSprite;

    [Header("Pickup Text")]
    public Text itemName;

    [Header("Room Close Buttons")]
    public List<GameObject> closeButtons = new List<GameObject>();
    private GameObject activePanelCloseButton; 

    [System.Serializable]
    public class RoomItem
    {
        public SpriteRenderer renderer;
        public string pickupText;
        public Sprite inventorySprite;
    }

    [Header("Room Items")]
    public List<RoomItem> roomItems = new List<RoomItem>();

    [Header("Inventory Slots")]
    public List<SpriteRenderer> slots = new List<SpriteRenderer>();
    private int currentSlotIndex = 0;

    public List<SpriteRenderer> secretClueItems = new List<SpriteRenderer>();
    public List<SpriteRenderer> secretClueSlots = new List<SpriteRenderer>();
    public List<Sprite> secretClueSprites = new List<Sprite>();
    private const string SECRET_TEXT = "You've obtained a secret clue.";

    private SpriteRenderer backRenderer;
    private bool backVisible;
    private Coroutine backFadeRoutine;
    private Coroutine textRoutine;

    private void Start()
    {
        inventoryPanel.SetActive(false);
        InventoryCloseButton.SetActive(false);
        itemName.gameObject.SetActive(false);

        backRenderer = backButton.GetComponent<SpriteRenderer>();
        SetBackInstant(false);
    }

    private void Update()
    {
        HandleClick();
        HandleBackButton();
    }

    private void HandleClick()
    {
        if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame)
            return;

        Vector2 pos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Collider2D hit = Physics2D.OverlapPoint(pos);
        if (!hit) return;

        GameObject clicked = hit.gameObject;

        if (clicked == Bag)
        {
            OpenInventory();
            return;
        }

        if (clicked == InventoryCloseButton)
        {
            CloseInventory();
            return;
        }


        foreach (RoomItem item in roomItems)
        {
            if (item.renderer && clicked == item.renderer.gameObject)
            {
                PickRoomItem(item);
                return;
            }
        }

        for (int i = 0; i < secretClueItems.Count; i++)
        {
            if (secretClueItems[i] && clicked == secretClueItems[i].gameObject)
            {
                PickSecretClue(i);
                return;
            }
        }
    }

    private void OpenInventory()
    {
        inventoryPanel.SetActive(true);
        InventoryCloseButton.SetActive(true);

        activePanelCloseButton = null;
        foreach (GameObject btn in closeButtons)
        {
            if (btn != null && btn.activeSelf)
            {
                activePanelCloseButton = btn;
                btn.SetActive(false);
                break;
            }
        }
    }

    private void CloseInventory()
    {
        inventoryPanel.SetActive(false);
        InventoryCloseButton.SetActive(false);

        // Restore correct close button
        if (activePanelCloseButton != null)
            activePanelCloseButton.SetActive(true);
    }

    private void PickRoomItem(RoomItem item)
    {
        if (currentSlotIndex >= slots.Count) return;

        slots[currentSlotIndex].sprite = item.inventorySprite;
        currentSlotIndex++;

        ShowPickupText(item.pickupText);

        Destroy(item.renderer.gameObject);
        item.renderer = null;
    }

    private void PickSecretClue(int index)
    {
        if (index >= secretClueSlots.Count) return;

        secretClueSlots[index].sprite = secretClueSprites[index];
        ShowPickupText(SECRET_TEXT);

        Destroy(secretClueItems[index].gameObject);
        secretClueItems[index] = null;
    }

    private void HandleBackButton()
    {
        bool show = true;

        if (inventoryPanel.activeSelf)
            show = false;

        foreach (GameObject btn in closeButtons)
            if (btn != null && btn.activeSelf)
                show = false;

        if (backgroundRenderer && backgroundRenderer.sprite == frontViewSprite)
            show = false;

        UpdateBackFade(show);
    }

    private void UpdateBackFade(bool show)
    {
        if (show == backVisible) return;

        backVisible = show;
        if (backFadeRoutine != null)
            StopCoroutine(backFadeRoutine);

        backFadeRoutine = StartCoroutine(FadeBack(show));
    }

    private IEnumerator FadeBack(bool fadeIn)
    {
        backButton.SetActive(true);
        float t = 0f;
        float d = 0.1f;

        Color c = backRenderer.color;
        float a0 = fadeIn ? 0 : 1;
        float a1 = fadeIn ? 1 : 0;

        while (t < d)
        {
            t += Time.deltaTime;
            c.a = Mathf.Lerp(a0, a1, t / d);
            backRenderer.color = c;
            yield return null;
        }

        c.a = a1;
        backRenderer.color = c;

        if (!fadeIn)
            backButton.SetActive(false);
    }

    private void SetBackInstant(bool show)
    {
        backVisible = show;
        backButton.SetActive(show);

        Color c = backRenderer.color;
        c.a = show ? 1 : 0;
        backRenderer.color = c;
    }

    private void ShowPickupText(string msg)
    {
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
