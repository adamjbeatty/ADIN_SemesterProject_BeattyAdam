using UnityEngine;

[CreateAssetMenu(fileName = "Lifesteal", menuName = "Item Effect/Vamp")]
public class LifeSteal : Effect
{
    public float percentage;
    public string requiredType;
    public override void HitAttack(Unit host = null, Unit target = null, int damage = 0, string type = null)
    {
        if(requiredType == "Any" || requiredType == type)
        {
            host.Heal((int)(damage * percentage));
        }
    }



    #region Empty Ovverides
    public override void GotHit(Unit host = null, Unit attacker = null, int damage = 0) {}
    #endregion
}
