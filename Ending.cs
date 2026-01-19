using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Ending : MonoBehaviour
{
    [Header("Visuals")]
    public SpriteRenderer backgroundRenderer;

    [Header("Suspect (Jail Result)")]
    public List<Sprite> SuspectBackgrounds;

    [Header("Ending Backgrounds")]
    public List<Sprite> GoodEndingBackgrounds;
    public List<Sprite> BadEndingBackgrounds;
    public List<Sprite> SecretEndingBackgrounds;
    public List<Sprite> OpenEndingBackgrounds;

    [Header("Ending Texts")]
    [TextArea(5, 10)] public List<string> GoodEndingTexts;
    [TextArea(5, 10)] public List<string> BadEndingTexts;
    [TextArea(5, 10)] public List<string> SecretEndingTexts;
    [TextArea(5, 10)] public List<string> OpenEndingTexts;

    [Header("UI")]
    public Button nextButton;
    public Button previousButton;
    public Text endingText;

    [Header("References")]
    public Prosecute prosecuteScript;
    public List<SpriteRenderer> Slots;
    public List<SpriteRenderer> SecretClue;

    // ================= RUNTIME COUNTS =================
    public int clueCount { get; private set; }
    public int secretCount { get; private set; }

    // ================= INTERNAL =================
    private List<(Sprite bg, string text)> endingSlides = new();
    private int slideIndex = 0;
    private bool inEndingSlides = false; // 🔒 HARD LOCK

    // ================= UPDATE =================
    void Update()
    {
        UpdateClueCounts();
    }

    private void UpdateClueCounts()
    {
        clueCount = 0;
        secretCount = 0;

        foreach (var s in Slots)
            if (s != null && s.sprite != null)
                clueCount++;

        foreach (var s in SecretClue)
            if (s != null && s.sprite != null)
                secretCount++;
    }

    // ================= ENTRY =================
    public void TriggerEnding()
    {
        ShowSuspectResult();

        nextButton.onClick.RemoveAllListeners();
        previousButton.onClick.RemoveAllListeners();

        nextButton.onClick.AddListener(ProceedToEnding);
        previousButton.interactable = false;
    }

    // ================= SUSPECT RESULT =================
    private void ShowSuspectResult()
    {
        int suspect = prosecuteScript.ChosenSuspectIndex;

        if (suspect >= 0 && suspect < SuspectBackgrounds.Count)
            backgroundRenderer.sprite = SuspectBackgrounds[suspect];

        previousButton.interactable = false;
    }

    // ================= ONE-WAY TRANSITION =================
    private void ProceedToEnding()
    {
        if (inEndingSlides) return;

        inEndingSlides = true;

        BuildEndingSlides();
        slideIndex = 0;

        nextButton.onClick.RemoveAllListeners();
        previousButton.onClick.RemoveAllListeners();

        nextButton.onClick.AddListener(NextSlide);
        previousButton.onClick.AddListener(PreviousSlide);

        ShowSlide();
    }

    // ================= ENDING LOGIC =================
    private void BuildEndingSlides()
    {
        int totalClues = clueCount + secretCount;
        int suspect = prosecuteScript.ChosenSuspectIndex;

        endingSlides.Clear();


        if(suspect == 1)
        {
            if(totalClues < 5)
            {
                Suspect2(OpenEndingBackgrounds, OpenEndingTexts);
            } 
            else if (totalClues >= 5)
            {
                //Good ending scenes

                if(totalClues < 12)
                {
                   //good last scene. restart, exit.
                } 
                else if (clueCount == 8 && secretCount == 4)
                {
                    Suspect2(SecretEndingBackgrounds, SecretEndingTexts);
                }
            
            
        }       if (totalClues < 5)
            Suspect2(OpenEndingBackgrounds, OpenEndingTexts);
        else if (clueCount == 8 && secretCount == 4 && suspect == 1)
            Suspect2(SecretEndingBackgrounds, SecretEndingTexts);
        else if (totalClues >= 5 && suspect == 1)
            Suspect2(GoodEndingBackgrounds, GoodEndingTexts);
        else
            Suspect2(BadEndingBackgrounds, BadEndingTexts);
    }

    private void Suspect2(List<Sprite> backgrounds, List<string> texts)
    {
        for (int i = 0; i < backgrounds.Count && i < texts.Count; i++)
            endingSlides.Add((backgrounds[i], texts[i]));
    }

    // ================= SLIDESHOW =================
    private void ShowSlide()
    {
        var slide = endingSlides[slideIndex];
        backgroundRenderer.sprite = slide.bg;
        endingText.text = slide.text;

        previousButton.interactable = slideIndex > 0;
    }

    private void NextSlide()
    {
        if (slideIndex < endingSlides.Count - 1)
        {
            slideIndex++;
            ShowSlide();
        }
    }

    private void PreviousSlide()
    {
        if (slideIndex > 0)
        {
            slideIndex--;
            ShowSlide();
        }
    }
}
