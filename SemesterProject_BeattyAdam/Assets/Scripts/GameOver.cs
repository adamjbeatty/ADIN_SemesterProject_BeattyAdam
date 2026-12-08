using UnityEngine;

public class GameOver : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void ResetGame()
    {
        GlobalData.Instance.ResetGame();
    }

    public void Load()
    {
        CanvasScript.Instance.gameObject.SetActive(true);
        GlobalData.Instance.LoadGame();
    }

    public void Quit()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}
