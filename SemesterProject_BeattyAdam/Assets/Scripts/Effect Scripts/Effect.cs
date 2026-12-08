using System;
using UnityEngine;

public abstract class Effect : ScriptableObject
{
    public Type type;
    public abstract void HitAttack(Unit host = null, Unit target = null, int damage = 0, string type = null);
    //public abstract void DealtDamage(Unit host = null, Unit target = null, int damage = 0);
    public abstract void GotHit(Unit host = null, Unit attacker = null, int damage = 0);

    public enum Type {Lifesteal, ExtraDam, Recovery}
}