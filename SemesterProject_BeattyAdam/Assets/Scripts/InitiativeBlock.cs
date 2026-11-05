using NUnit.Framework.Internal;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InitiativeBlock : MonoBehaviour
{
    public Unit unit;
    [SerializeField] Transform raw;
    [SerializeField] Transform text;
    private Texture2D image;
    public Image border;
    CanvasScript canvas;
    BoothCam booth;

    void Awake()
    {
        
    }

    void Start()
    {
        canvas = FindAnyObjectByType<CanvasScript>();
        booth = FindAnyObjectByType<BoothCam>();
    }

    public void Color(Color32 newColor)
    {
        GetComponent<UnityEngine.UI.Image>().color = newColor;
        border.color = newColor;
    }


    public void Init(Transform unitTransform, string nameText)
    {
        canvas = FindAnyObjectByType<CanvasScript>();
        booth = FindAnyObjectByType<BoothCam>();

        unit = unitTransform.GetComponent<Unit>();

        image = booth.Photograph(unitTransform);

        raw.GetComponent<RawImage>().texture = image;
        text.GetComponent<TextMeshProUGUI>().text = nameText;

        canvas.AddInitiativeBlock(transform);
    }

    public void deconstruct()
    {
        Destroy(image);
        Destroy(gameObject);
    }
}
