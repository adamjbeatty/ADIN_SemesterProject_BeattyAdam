using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public class CustomEquip : MonoBehaviour
{
    public String itemName;
    public Equip template;
    public List<Effect> effects;

    public List<Effect> AllEffects()
    {
        List<Effect> returnList = new List<Effect>();
        returnList = effects.Concat(template.effects).ToList();

        return returnList;
    }
}
