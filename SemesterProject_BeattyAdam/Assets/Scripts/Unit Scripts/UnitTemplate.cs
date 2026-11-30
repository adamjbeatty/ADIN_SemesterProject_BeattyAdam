using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "New Unit Template", menuName = "Units")]
public class UnitTemplate : ScriptableObject
{
    public enum Type {Basic, Support, Tank, Elite};
    public Type type;

    public int templateID;
    public int health;
    public int speed;
    public int defense;
    public int damageReduction;
    public int actions;
    public int value;

    public GameObject model;

    //List of lists which contain the possible spawn loadouts of this unit. Order is [0: armor, 1: LHand, 2: RHand, 3-5: Accessories 1-3]
    [System.Serializable]
    public class ListWrapper
    {
        public List<Equip> gear = new List<Equip>();
    }
    public List<ListWrapper> loadouts = new List<ListWrapper>();

    //Unarmed melee
    public float meleeRange;
    public int meleeDamage;

    //Natural ranged weapon such as acid spit
    public float LongRange;
    public int longDamage;
}
