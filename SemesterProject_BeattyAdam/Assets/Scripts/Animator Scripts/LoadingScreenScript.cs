using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LoadingScreenScript : MonoBehaviour
{
    
    [SerializeField] GameObject BG;
    [SerializeField] GameObject image;
    [SerializeField] Image slider;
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
    }

    public void Hide()
    {
        print("Hiding");
        gameObject.SetActive(false);
    }


    public void LoadScene(string sceneName)
    {
        Show();
        StartCoroutine(CoLoad(sceneName));
    }

    public IEnumerator CoLoad(string SceneName)
    {

        AsyncOperation operation = SceneManager.LoadSceneAsync(SceneName);

        while (!operation.isDone)
        {
            float progress = Mathf.Clamp01(operation.progress / 0.9f);
            print($"{operation.isDone} : {progress}");
            
            slider.fillAmount = progress;

            yield return null;
        }
        
        Time.timeScale = 1;
        yield return new WaitForSeconds(0.5f);
    
        Hide();
    }
}
