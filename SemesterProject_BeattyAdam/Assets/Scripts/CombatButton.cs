using UnityEngine;


public class CombatButton : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void OnClick()
    {
        int random = Random.Range(2, 7); 
        GlobalData.Instance.CombatSetup($"Level{random}");
    }
}
