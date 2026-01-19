using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class Dialogue : MonoBehaviour
{
    [Header("UI")]
    public Text textComponent;
    public Button nextButton;
    public Button previousButton;
    public Button skipButton;
    public Button exitButton;

    [Header("Fade")]
    public CanvasGroup mainUIGroup;
    public float fadeDuration = 0.5f;

    [Header("Dialogue")]
    [TextArea(5, 10)]
    public string[] lines;
    public float textSpeed = 0.03f;

    [Header("Background")]
    public SpriteRenderer backgroundRenderer;
    public Sprite[] backgroundSprites;

    [Header("Door")]
    public GameObject Door;

    private int panelIndex = 0;
    private int pageIndex = 0;

    private List<string> pages = new List<string>();
    private Coroutine typingCoroutine;
    private Coroutine fadeCoroutine;

    private bool endFadeTriggered = false;

    void Start()
    {
        nextButton.onClick.AddListener(OnNextClicked);
        previousButton.onClick.AddListener(OnPreviousClicked);
        skipButton.onClick.AddListener(OnSkipClicked);
        exitButton.onClick.AddListener(OnExitClicked);

        if (Door != null)
            Door.SetActive(false);

        mainUIGroup.alpha = 1f;
        mainUIGroup.interactable = true;
        mainUIGroup.blocksRaycasts = true;

        LoadPanel(0);
    }

    public void Update()
    {
        CheckDoorCondition();
        CheckEndFadeCondition();
        HandleClicks();
    }

    // ================= PANEL & PAGE =================

    void HandleClicks()
    {
        if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame)
            return;

        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);
        if (hit.collider == null) return;

        GameObject clicked = hit.collider.gameObject;

        if(clicked == Door)
        {
            SceneManager.LoadScene("Gameplay");
        }
    }

    void LoadPanel(int index)
    {
        panelIndex = Mathf.Clamp(index, 0, lines.Length - 1);
        pageIndex = 0;

        if (backgroundRenderer != null && panelIndex < backgroundSprites.Length)
            backgroundRenderer.sprite = backgroundSprites[panelIndex];

        SplitIntoPages(lines[panelIndex]);
        StartTyping();
        UpdatePreviousButton();
    }

    void SplitIntoPages(string text)
    {
        pages.Clear();

        string[] splitPages = text.Split(
            new string[] { "<Page>" },
            System.StringSplitOptions.None
        );

        foreach (string page in splitPages)
            pages.Add(page.Trim());
    }

    // ================= TYPING =================

    void StartTyping()
    {
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        textComponent.text = "";
        typingCoroutine = StartCoroutine(TypePage(pages[pageIndex]));
    }

    IEnumerator TypePage(string page)
    {
        foreach (char c in page)
        {
            textComponent.text += c;
            yield return new WaitForSeconds(textSpeed);
        }
    }

    bool IsTyping()
    {
        return textComponent.text != pages[pageIndex];
    }

    // ================= BUTTONS =================

    void OnNextClicked()
    {
        if (IsTyping())
        {
            StopCoroutine(typingCoroutine);
            textComponent.text = pages[pageIndex];
            return;
        }

        if (pageIndex < pages.Count - 1)
        {
            pageIndex++;
            StartTyping();
            return;
        }

        if (panelIndex < lines.Length - 1)
            LoadPanel(panelIndex + 1);
    }

    void OnPreviousClicked()
    {
        if (pageIndex > 0)
        {
            pageIndex--;
            StartTyping();
            return;
        }

        if (panelIndex > 0)
            LoadPanel(panelIndex - 1);
    }

    void OnSkipClicked()
    {
        if (panelIndex >= 0 && panelIndex <= 4)
        {
            LoadPanel(6);
            return;
        }

        if (panelIndex >= 5 && panelIndex <= 7)
        {
            LoadPanel(8);
            return;
        }
    }

    void UpdatePreviousButton()
    {
        bool canGoBack = !(panelIndex == 0 && pageIndex == 0);
        previousButton.gameObject.SetActive(canGoBack);
        previousButton.interactable = canGoBack;
    }

    void OnExitClicked()
    {
        gameObject.SetActive(false);
    }

    // ================= DOOR =================

    void CheckDoorCondition()
    {
        if (Door == null) return;

        bool isLastLine = panelIndex == lines.Length - 1;
        bool isLastBackground = panelIndex == backgroundSprites.Length - 1;
        bool isLastPage = pageIndex == pages.Count - 1 && !IsTyping();

        Door.SetActive(isLastLine && isLastBackground && isLastPage);
    }

    // ================= END FADE =================

    void CheckEndFadeCondition()
    {
        if (endFadeTriggered) return;

        bool isLastLine = panelIndex == lines.Length - 1;
        bool isLastBackground = panelIndex == backgroundSprites.Length - 1;
        bool isLastPage = pageIndex == pages.Count - 1 && !IsTyping();

        if (isLastLine && isLastBackground && isLastPage)
        {
            endFadeTriggered = true;
            StartCoroutine(FadeOutAndStay());
        }
    }

    IEnumerator FadeOutAndStay()
    {
        float time = 0f;
        float startAlpha = mainUIGroup.alpha;

        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            mainUIGroup.alpha = Mathf.Lerp(startAlpha, 0f, time / fadeDuration);
            yield return null;
        }

        mainUIGroup.alpha = 0f;
        mainUIGroup.interactable = false;
        mainUIGroup.blocksRaycasts = false;
    }
}
