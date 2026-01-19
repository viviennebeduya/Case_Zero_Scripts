using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class BackgroundHandler : MonoBehaviour
{
    [Header("Background")]
    [SerializeField] private SpriteRenderer backgroundRenderer;
    [SerializeField] private List<Sprite> backgrounds = new List<Sprite>();

    [Header("Back Button")]
    public GameObject backButton;

    [Header("UI Panels")]
    public List<GameObject> panels = new List<GameObject>();

    [Header("Doors")]
    public GameObject bedroomDoor;
    public GameObject bathroomDoor;
    public GameObject kitchenDoor;
    public GameObject livingRoomDoor;

    [Header("Rooms")]
    public GameObject bathroom;
    public GameObject livingRoom;
    public GameObject bedroom;
    public GameObject kitchen;

    private int currentIndex = 0;

    private Coroutine backButtonRoutine;
    private Coroutine roomRoutine;

    private bool lastBackButtonState = false;
    private SpriteRenderer backButtonRenderer;

    private void Start()
    {
        backButtonRenderer = backButton.GetComponent<SpriteRenderer>();
        backButton.SetActive(false);
        SetBackground(0);
    }

    private void Update()
    {
        HandleDoors();
        HandleMouseClick();
        HandleBackButtonVisibility();
    }

    private void HandleDoors()
    {
        SetDoorsActive(currentIndex == 0 && !IsAnyPanelOpen());
    }

    private bool IsAnyPanelOpen()
    {
        foreach (GameObject panel in panels)
            if (panel != null && panel.activeInHierarchy)
                return true;
        return false;
    }

    private void HandleBackButtonVisibility()
    {
        bool shouldShow = currentIndex != 0 && !IsAnyPanelOpen();

        if (shouldShow != lastBackButtonState)
        {
            if (backButtonRoutine != null)
                StopCoroutine(backButtonRoutine);

            backButtonRoutine = StartCoroutine(FadeBackButton(shouldShow));
            lastBackButtonState = shouldShow;
        }
    }

    private IEnumerator FadeBackButton(bool show)
    {
        if (show) backButton.SetActive(true);

        float start = backButtonRenderer.color.a;
        float end = show ? 1f : 0f;
        float t = 0f;

        while (t < 0.1f)
        {
            t += Time.deltaTime;
            float a = Mathf.Lerp(start, end, t / 0.1f);
            backButtonRenderer.color = new Color(1, 1, 1, a);
            yield return null;
        }

        if (!show)
            backButton.SetActive(false);
    }

    private void HandleMouseClick()
    {
        if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame)
            return;

        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);
        if (hit.collider == null) return;

        GameObject clicked = hit.collider.gameObject;

        if (clicked == backButton)
        {
            SetBackground(0);
            ForceDisableRooms();
            return;
        }

        if (currentIndex != 0) return;

        if (clicked == bedroomDoor) { SetBackground(1); ActivateRoomWithDelay(bedroom); }
        else if (clicked == bathroomDoor) { SetBackground(2); ActivateRoomWithDelay(bathroom); }
        else if (clicked == livingRoomDoor) { SetBackground(3); ActivateRoomWithDelay(livingRoom); }
        else if (clicked == kitchenDoor) { SetBackground(4); ActivateRoomWithDelay(kitchen); }
    }

    private void ActivateRoomWithDelay(GameObject room)
    {
        if (roomRoutine != null) StopCoroutine(roomRoutine);
        roomRoutine = StartCoroutine(ActivateRoomAfterDelay(room));
    }

    private IEnumerator ActivateRoomAfterDelay(GameObject room)
    {
        yield return new WaitForSeconds(0.1f);
        room.SetActive(true);
    }

    private void ForceDisableRooms()
    {
        if (roomRoutine != null) StopCoroutine(roomRoutine);
        bedroom.SetActive(false);
        bathroom.SetActive(false);
        livingRoom.SetActive(false);
        kitchen.SetActive(false);
    }

    public void SetBackground(int index)
    {
        if (index < 0 || index >= backgrounds.Count) return;
        currentIndex = index;
        backgroundRenderer.sprite = backgrounds[index];
        ForceDisableRooms();
    }

    private void SetDoorsActive(bool state)
    {
        bedroomDoor.SetActive(state);
        bathroomDoor.SetActive(state);
        livingRoomDoor.SetActive(state);
        kitchenDoor.SetActive(state);
    }
}
