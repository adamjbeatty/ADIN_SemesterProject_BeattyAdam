using UnityEngine;
using TMPro;

public class StatDisplaylock : MonoBehaviour
{
    public string statName;
    public string statValue;

    //[Serializfield] Transform nameText;
    public Transform valueText;

    public void setValueInt(int value)
    {
        statValue = $"{value}";
        valueText.GetComponent<TextMeshProUGUI>().text = statValue;

    }
    public void setValuePercent(float value)
    {
        statValue = $"{value:P0}";
        valueText.GetComponent<TextMeshProUGUI>().text = statValue;
    }
    public void setValueFloat(float value)
    {
        statValue = $"{value}";
        valueText.GetComponent<TextMeshProUGUI>().text = statValue;
    }

    public void resetValue()
    {
        statValue = "0";
        valueText.GetComponent<TextMeshProUGUI>().text = statValue;
    }
}
