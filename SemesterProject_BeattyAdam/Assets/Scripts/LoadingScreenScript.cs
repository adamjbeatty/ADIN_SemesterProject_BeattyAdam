using System;
using System.Collections.Generic;
using Microsoft.Unity.VisualStudio.Editor;
using UnityEngine;
using UnityEngine.UI;

public class LoadingScreenScript : MonoBehaviour
{
    
    [SerializeField] GameObject BG;
    [SerializeField] GameObject image;
    [SerializeField] LoadTextAnimCode text;
    [SerializeField] List<Sprite> displayImages;

    public static LoadingScreenScript Instance { get; private set;}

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

    void Start()
    {
        gameObject.SetActive(false);
    }

    public void Show()
    {
        gameObject.SetActive(true);
        image.GetComponent<UnityEngine.UI.Image>().sprite = displayImages[UnityEngine.Random.Range(0,displayImages.Count)];
        text.Iterate();
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
