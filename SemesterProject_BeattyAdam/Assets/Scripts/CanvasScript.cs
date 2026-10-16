using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CanvasScript : MonoBehaviour
{
    [SerializeField] Transform moveButton;
    [SerializeField] Transform meleeButton;
    [SerializeField] Transform shootButton;
    [SerializeField] Transform turnButton;

    [SerializeField] Transform turnText;
    [SerializeField] Transform directionText;
    [SerializeField] Transform endText;

    [SerializeField] Transform Initiative;
    public GameObject FriendlyUnitDisplay;


    public static CanvasScript Instance { get; private set;}

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }



    public void BlockAllButtons()
    {
        moveButton.GetComponent<Button>().interactable = false;
        meleeButton.GetComponent<Button>().interactable = false;
        shootButton.GetComponent<Button>().interactable = false;
    }
    public void BlockMoveButton()
    {
        shootButton.GetComponent<Button>().interactable = false;
    }
    public void BlockMeleeButton()
    {
        shootButton.GetComponent<Button>().interactable = false;
    }
    public void BlockShootButton()
    {
        shootButton.GetComponent<Button>().interactable = false;
    }
    public void BlockTurnButton()
    {
        shootButton.GetComponent<Button>().interactable = false;
        turnButton.gameObject.SetActive(false);
    }





    public void UnblockAllButtons()
    {
        moveButton.GetComponent<Button>().interactable = true;
        meleeButton.GetComponent<Button>().interactable = true;
        shootButton.GetComponent<Button>().interactable = true;
    }
    public void UnblockMoveButton()
    {
        shootButton.GetComponent<Button>().interactable = true;
    }
    public void UnblockMeleeButton()
    {
        shootButton.GetComponent<Button>().interactable = true;
    }
    public void UnblockShootButton()
    {
        shootButton.GetComponent<Button>().interactable = true;
    }
    public void UnblockTurnButton()
    {
        shootButton.GetComponent<Button>().interactable = true;
        turnButton.gameObject.SetActive(true);
    }




    public void ShowEndText()
    {
        endText.GetComponent<TextMeshProUGUI>().enabled = true;
    }
    public void HideEndText()
    {
        endText.GetComponent<TextMeshProUGUI>().enabled = false;
    }




    public void SetTurnText(string newText)
    {
        turnText.GetComponent<TextMeshProUGUI>().text = newText;
    }
    public void SetDirectionText(string newText)
    {
        directionText.GetComponent<TextMeshProUGUI>().text = newText;
    }



    public void AddInitiativeBlock(Transform block)
    {
        block.SetParent(Initiative, false);
    }



    public void ShowUnitDisplay()
    {
        FriendlyUnitDisplay.SetActive(true);
    }

    public void HideUnitDisplay()
    {
        FriendlyUnitDisplay.SetActive(false);
    }
}
