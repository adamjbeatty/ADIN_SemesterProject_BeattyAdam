using UnityEngine;
using TMPro;
using Unity.VisualScripting;
using UnityEngine.UI;

public class StatsUI : MonoBehaviour
{
    [SerializeField] Transform nameText;
    [SerializeField] Transform divider1;
    [SerializeField] Transform descText;
    [SerializeField] Transform divider2;
    [SerializeField] Transform statsLabel;

    [SerializeField] Transform RRDisplay;
    [SerializeField] StatDisplaylock rangedRange;
    [SerializeField] Transform RDDisplay;
    [SerializeField] StatDisplaylock rangedDamage;
    [SerializeField] Transform MRDisplay;
    [SerializeField] StatDisplaylock meleeRange;
    [SerializeField] Transform MDDisplay;
    [SerializeField] StatDisplaylock meleeDamage;
    [SerializeField] Transform ADisplay;
    [SerializeField] StatDisplaylock armor;
    [SerializeField] Transform DRDisplay;
    [SerializeField] StatDisplaylock damageReduction;
    [SerializeField] Transform HMDisplay;
    [SerializeField] StatDisplaylock healthMod;
    [SerializeField] Transform SMDisplay;
    [SerializeField] StatDisplaylock speedMod;
    [SerializeField] Transform AMDisplay;
    [SerializeField] StatDisplaylock actionMod;

    [SerializeField] Transform divider3;
    [SerializeField] Transform abilitiesLabel;


    public void HideData()
    {
        DisplayData(null);

        nameText.GetComponent<TextMeshProUGUI>().enabled = false;
        divider1.GetComponent<TextMeshProUGUI>().enabled = false;
        descText.GetComponent<TextMeshProUGUI>().enabled = false;
        divider2.GetComponent<TextMeshProUGUI>().enabled = false;
        statsLabel.GetComponent<TextMeshProUGUI>().enabled = false;
        divider3.GetComponent<TextMeshProUGUI>().enabled = false;
        abilitiesLabel.GetComponent<TextMeshProUGUI>().enabled = false;
    }
    public void DisplayData(Equip item)
    {
        nameText.GetComponent<TextMeshProUGUI>().enabled = true;
        divider1.GetComponent<TextMeshProUGUI>().enabled = true;
        descText.GetComponent<TextMeshProUGUI>().enabled = true;
        divider2.GetComponent<TextMeshProUGUI>().enabled = true;
        statsLabel.GetComponent<TextMeshProUGUI>().enabled = true;


        if(item != null)
        {
            nameText.GetComponent<TextMeshProUGUI>().text = item.itemName;
            descText.GetComponent<TextMeshProUGUI>().text = item.itemDescription;
        }

        if(item != null && item.longRange != 0)
        {
            rangedRange.gameObject.SetActive(true);
            rangedRange.setValueFloat(item.longRange);
        }
        else
        {
            rangedRange.resetValue();
            rangedRange.gameObject.SetActive(false);
        }
        if(item != null && item.longDamage != 0)
        {
            rangedDamage.gameObject.SetActive(true);
            rangedDamage.setValueInt(item.longDamage);
        }
        else
        {
            rangedDamage.resetValue();
            rangedDamage.gameObject.SetActive(false);
        }
        if(item != null && item.meleeRange != 0)
        {
            meleeRange.gameObject.SetActive(true);
            meleeRange.setValueFloat(item.meleeRange);
        }
        else
        {
            meleeRange.resetValue();
            meleeRange.gameObject.SetActive(false);
        }
        if(item != null && item.meleeDamage != 0)
        {
            meleeDamage.gameObject.SetActive(true);
            meleeDamage.setValueInt(item.meleeDamage);
        }
        else
        {
            meleeDamage.resetValue();
            meleeDamage.gameObject.SetActive(false);
        }


        if(item != null && (item.armor != 0 || item.damageReduction != 0))
        {
            armor.gameObject.SetActive(true);
            armor.setValueInt(item.armor);

            damageReduction.gameObject.SetActive(true);
            damageReduction.setValuePercent(item.damageReduction);
        }
        else
        {
            armor.resetValue();
            armor.gameObject.SetActive(false);

            damageReduction.resetValue();
            damageReduction.gameObject.SetActive(false);
        }


        if(item != null && item.healthMod != 0)
        {
            healthMod.gameObject.SetActive(true);
            healthMod.setValueInt(item.healthMod);
        }
        else
        {
            healthMod.resetValue();
            healthMod.gameObject.SetActive(false);
        }
        if(item != null && item.speedMod != 0)
        {
            speedMod.gameObject.SetActive(true);
            speedMod.setValueInt(item.speedMod);
        }
        else
        {
            speedMod.resetValue();
            speedMod.gameObject.SetActive(false);
        }
        if(item != null && item.actionMod != 0)
        {
            actionMod.gameObject.SetActive(true);
            actionMod.setValueInt(item.actionMod);
        }
        else
        {
            actionMod.resetValue();
            actionMod.gameObject.SetActive(false);
        }

        foreach(RectTransform child in GetComponentsInChildren<RectTransform>())
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(child);
        }
        LayoutRebuilder.ForceRebuildLayoutImmediate(GetComponent<RectTransform>());
    }

}
