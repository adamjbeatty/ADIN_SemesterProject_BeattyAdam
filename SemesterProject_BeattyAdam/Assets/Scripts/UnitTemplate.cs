using UnityEngine;

[CreateAssetMenu(fileName = "New Unit Template", menuName = "Units")]
public class UnitTemplate : ScriptableObject
{
    public int health;
    public int speed;
    public int defense;
    public int damageReduction;
    public int actions;

    public GameObject model;

    //Unarmed melee
    public float meleeRange;
    public int meleeDamage;

    //Natural ranged weapon such as acid spit
    public float LongRange;
    public int longDamage;
}
