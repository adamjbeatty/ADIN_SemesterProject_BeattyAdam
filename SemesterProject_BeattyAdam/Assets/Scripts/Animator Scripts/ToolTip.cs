using System;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEditor;

public class ToolTip : MonoBehaviour
{
    [SerializeField] TMP_Text textObj;
    [SerializeField] RectTransform parentCanvas;
    private RectTransform rect;

    public static ToolTip Instance { get; private set;}

    private void Awake()
    {

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        gameObject.SetActive(false);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rect = GetComponent<RectTransform>();
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 target = Mouse.current.position.ReadValue() + new Vector2(0f,35f);

        float halfCanvasWidth = parentCanvas.rect.width * 0.5f;
        float halfElementWidth = rect.rect.width * rect.localScale.x * 0.5f;


        float minX = 0 + halfElementWidth;
        float maxX = (halfCanvasWidth * 2) - halfElementWidth;

        float preClampX = target.x;

        target.x = Mathf.Clamp(target.x, minX, maxX);

        transform.position = target;
    }

    public void DisplayTip(string text)
    {
        gameObject.SetActive(true);
        textObj.text = text;
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
