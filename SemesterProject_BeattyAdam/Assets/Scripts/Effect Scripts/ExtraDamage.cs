using UnityEngine;
using UnityEngine.InputSystem.Interactions;

[CreateAssetMenu(fileName = "Extra Damage", menuName = "Item Effect/XDam")]
public class ExtraDamage : Effect
{
    public int extraDamage;
    public string requiredType;
    public override void HitAttack(Unit host = null, Unit target = null, int damage = 0, string type = null)
    {
        if(requiredType == "Any" || requiredType == type)
        {
            Debug.Log("Dealing extra damage");
            target.Damage(extraDamage, true);
        }
    }

    #region Empty Ovverides
    public override void GotHit(Unit host = null, Unit attacker = null, int damage = 0) {}
    #endregion
}