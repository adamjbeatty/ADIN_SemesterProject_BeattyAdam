using UnityEngine;
using TMPro;

public class CanvasScript : MonoBehaviour
{

    [SerializeField] Transform moveButton;
    private TextMeshPro moveText;
    
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //print(moveButton.GetComponent<TextMeshPro>());
        //moveText = moveButton.GetComponent<TextMeshPro>();
        //print(moveText);
        //ResetButtonSizes();
    }

    void ResetButtonSizes()
    {
        //moveText.enableAutoSizing = true;
    }
}
