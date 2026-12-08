using UnityEngine;
using TMPro;

public class AbilityDisplay : MonoBehaviour
{

    [SerializeField] TextMeshProUGUI nameText;
    [SerializeField] TextMeshProUGUI valueText;
    [SerializeField] TextMeshProUGUI secondaryDesc;
    [SerializeField] TextMeshProUGUI secondaryValueText;


    public void Init(ExtraDamage newEffect)
    {
        nameText.text = "Xtra Damage";
        valueText.text = newEffect.extraDamage.ToString();
        secondaryDesc.text = "On Type";
        secondaryValueText.text = newEffect.requiredType;
    }
    public void Init(LifeSteal newEffect)
    {
        nameText.text = "Lifesteal";
        valueText.text = $"{newEffect.percentage * 100}%";
        secondaryDesc.text = "On Type";
        secondaryValueText.text = newEffect.requiredType;
    }
    public void Init(Recovery newEffect)
    {
        nameText.text = "Recovery";
        valueText.text = newEffect.heal.ToString();
        secondaryDesc.text = "";
        secondaryValueText.text = "";
    }
    
}
