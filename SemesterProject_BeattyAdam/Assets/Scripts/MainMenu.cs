using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{

    [SerializeField] Button loadButton;

    void Start()
    {
        if(!PlayerPrefs.HasKey("saveData"))
        {
            loadButton.interactable = false;
        }
    }
    public void StartPresse()
    {
        PlayerPrefs.DeleteKey("saveData");
        PlayerPrefs.Save();

        LoadingScreenScript.Instance.LoadScene("Hub");
    }

    public void LoadPressed()
    {
        LoadingScreenScript.Instance.LoadScene("Hub");
    }

    public void QuitPressed()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}
