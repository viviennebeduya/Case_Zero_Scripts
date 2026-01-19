using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class ClueDescription : MonoBehaviour
{
    [Header("UI References")]
    public GameObject panel;
    public Text description;
    public GameObject trashcan;
    public GameObject previous; 
    public GameObject back; 

    private Hover hover;
    private bool waitingForContinue;
    private int showFrame;

    void Awake()
    {
        hover = GetComponent<Hover>();
    }

    void Start()
    {
        panel.SetActive(false);
        trashcan.SetActive(false);
    }

    void Update()
    {
        if (waitingForContinue &&
            Time.frameCount > showFrame &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            HideUI();
        }

        if(IsClicked(back))
        {
            ExitTrashcanMode();
        }
    }

    public void ShowClue(int index)
    {
        panel.SetActive(true);
        panel.transform.SetAsLastSibling();
        description.text = "";

        switch (index)
        {
            case 0: //trashcan (bathroom)
                EnterTrashcanMode();
                return;
            case 1: //hair (bathroom)
                description.text = "There are no gingers from the suspect pool, meaning you look at their eyebrows. The killer must’ve dyed their hair after killing.";
                break;
            case 3: //bloody towel (bathroom)
                description.text = "Bloody towel on the hamper.";
                break;

            case 4: //faucet (bathroom)
                description.text = "The killer must’ve cleaned himself before leaving.";
                break;
            case 5: //blood stain (bathroom)
                description.text = "The body was moved from the living room to the bathroom.";
                break;
            case 11: //shoe print (kitchen)
                description.text = "The Killer has small feet";
                break; 
;            case 13: //blood stain (living room)
                description.text = "The bloodspray is uneven, the killer must be smaller than the victim.";
                break; 
            case 14: //tiles (kitchen)
                break;
            default:
                panel.SetActive(false);
                return;
        }

        hover.SetInteractablesEnabled(false);
        waitingForContinue = true;
        showFrame = Time.frameCount;
    }

    void HideUI()
    {
        panel.SetActive(false);
        description.text = "";
        waitingForContinue = false;

        if (!trashcan.activeSelf)
        {
            hover.SetInteractablesEnabled(true);
            hover.SetInteractablesActive(true);
        }
    }

    private void EnterTrashcanMode()
    {
        panel.SetActive(false);
        trashcan.SetActive(true);
        previous.SetActive(false);

        hover.SetInteractablesEnabled(false);
        hover.SetInteractablesActive(false);
    }

    public void ExitTrashcanMode()
    {
        trashcan.SetActive(false);
        previous.SetActive(true);
        hover.SetInteractablesEnabled(true);
        hover.SetInteractablesActive(true);
    }

     private bool IsClicked(GameObject obj)
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            Collider2D col = obj.GetComponent<Collider2D>();
            if (col != null && col.OverlapPoint(mousePos))
            {
                return true;
            }
        }
        return false;
    }
}
