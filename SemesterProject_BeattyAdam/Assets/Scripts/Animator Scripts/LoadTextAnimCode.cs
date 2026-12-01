using System.Collections;
using TMPro;
using UnityEngine;

public class LoadTextAnimCode : MonoBehaviour
{
    [SerializeField] TMP_Text text;
    private int i = 10;

    void Start()
    {
        Iterate();
    }
    public void Iterate()
    {
        StartCoroutine("CoIterate");
    }
    public IEnumerator CoIterate()
    {
        if(i == 10)
        {
            i = 7;
        }
        else
        {
            i += 1;
        }

        text.maxVisibleCharacters = i;

        yield return new WaitForSeconds(0.5f);
        Iterate();
    }
}
