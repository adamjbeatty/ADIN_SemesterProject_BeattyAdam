using UnityEngine;
using UnityEngine.XR;

[CreateAssetMenu(fileName = "New Equip", menuName = "Equipment")]
public class Equip : ScriptableObject
{
    public string itemName;
    public Slot slot;
    public HandType type;
    public int handCount;

    public Texture2D sprite;
    public GameObject model;
    
    public int defenseValue;
    public float Range;
    public int Damage;


    public enum Slot {Armor, Held, Accessory}
    public enum HandType {None, Ranged, Melee, Defensive}
}

