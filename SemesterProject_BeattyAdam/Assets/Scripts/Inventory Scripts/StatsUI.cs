using UnityEngine;
using TMPro;
using Unity.VisualScripting;
using UnityEngine.UI;
using System.Collections.Generic;
using NUnit.Framework;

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
    [SerializeField] Transform abilityGrid;
    [SerializeField] GameObject abilityBlock;
    private List<GameObject> abilityBlocks = new List<GameObject>();


    public void HideData()
    {
        DisplayData(null);

        nameText.gameObject.SetActive(false);
        divider1.gameObject.SetActive(false);
        descText.gameObject.SetActive(false);
        divider2.gameObject.SetActive(false);
        statsLabel.gameObject.SetActive(false);
        divider3.gameObject.SetActive(false);
        abilitiesLabel.gameObject.SetActive(false);
    }
    public void DisplayData(Equip item)
    {
        nameText.gameObject.SetActive(true);
        divider1.gameObject.SetActive(true);
        descText.gameObject.SetActive(true);

        bool hasStat = false;

        if(item != null)
        {
            nameText.GetComponent<TextMeshProUGUI>().text = item.itemName;
            descText.GetComponent<TextMeshProUGUI>().text = item.itemDescription;
        }

        if(item != null && item.longRange != 0)
        {
            rangedRange.gameObject.SetActive(true);
            rangedRange.setValueFloat(item.longRange);
            hasStat = true;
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
            hasStat = true;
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
            hasStat = true;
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
            hasStat = true;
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

            hasStat = true;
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
            hasStat = true;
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
            hasStat = true;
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
            hasStat = true;
        }
        else
        {
            print(hasStat);
            actionMod.resetValue();
            actionMod.gameObject.SetActive(false);
        }

        if(hasStat)
        {
            divider2.gameObject.SetActive(true);
            //statsLabel.gameObject.SetActive(true);
        }
        else
        {
            divider2.gameObject.SetActive(false);
            statsLabel.gameObject.SetActive(false);
        }

        if(abilityBlocks.Count > 0)
        {
            foreach(GameObject block in abilityBlocks)
            {
                Destroy(block);
            }
        }
        if(item != null)
        {
            if(item.effects.Count > 0)
            {
                //abilitiesLabel.gameObject.SetActive(true);
                divider3.gameObject.SetActive(true);

                foreach(Effect effect in item.effects)
                {
                    GameObject block = Instantiate(abilityBlock);
                    block.transform.SetParent(abilityGrid, false);
                    abilityBlocks.Add(block);

                    if(effect is ExtraDamage xDam)
                    {
                        block.GetComponent<AbilityDisplay>().Init(xDam);
                    }
                    else if(effect is LifeSteal lSteal)
                    {
                        block.GetComponent<AbilityDisplay>().Init(lSteal);
                    }
                    else if(effect is Recovery rec)
                    {
                        block.GetComponent<AbilityDisplay>().Init(rec);
                    }
                }
            }
            else
            {
                abilitiesLabel.gameObject.SetActive(false);
                divider3.gameObject.SetActive(false);
            }
        }
        else
        {
            abilitiesLabel.gameObject.SetActive(false);
            divider3.gameObject.SetActive(false);
        }



        foreach(RectTransform child in GetComponentsInChildren<RectTransform>())
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(child);
        }
        LayoutRebuilder.ForceRebuildLayoutImmediate(GetComponent<RectTransform>());
    }

}
