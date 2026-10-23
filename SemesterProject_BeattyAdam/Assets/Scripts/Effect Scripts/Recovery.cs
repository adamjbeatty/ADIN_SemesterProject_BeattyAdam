using UnityEngine;

[CreateAssetMenu(fileName = "Recovery", menuName = "Item Effect/Rec")]
public class Recovery : Effect
{
    public int heal;
    public override void GotHit(Unit host = null, Unit attacker = null, int damage = 0)
    {
        host.Heal(heal);
    }

    #region Empty Ovverides
    public override void HitAttack(Unit host = null, Unit target = null, int damage = 0, string type = null) {}
    #endregion
}