using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

[CreateAssetMenu(fileName = "New Equip", menuName = "Equipment")]
public class Equip : ScriptableObject
{
    public string itemName;
    public string itemDescription;
    public int itemID;
    public Slot slot;
    public Type type;
    public int handCount;

    public Sprite sprite;
    public List<GameObject> models;
    
    #region stat modifiers
    public float damageReduction;
    public int armor;
    public int healthMod;
    public float longRange;
    public float meleeRange;
    public int longDamage;
    public int meleeDamage;
    public int speedMod;
    public int actionMod;
    #endregion

    public int cost;
    public int shopWeight;

    public List<Effect> effects;

    public enum Slot {Armor, Held, Accessory}
    public enum Type {Gun, Melee, Shield}
}

