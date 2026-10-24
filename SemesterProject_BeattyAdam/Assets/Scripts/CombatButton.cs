using UnityEngine;
using UnityEngine.SceneManagement;

public class CombatButton : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void OnClick()
    {
        foreach(Unit unit in GlobalData.Instance.playerUnits)
        {
            unit.inBattle = true;
        }
        int random = Random.Range(1, 5); 
        SceneManager.LoadScene($"Level{random}");
        GlobalData.Instance.CombatSetup();
    }
}
