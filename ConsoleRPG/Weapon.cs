public abstract class Weapon
{
    public int Damage { get; protected set; }
    public int BaseMagicDamage { get; protected set; }
    public TypeOfDamage DamageType { get; protected set; }
    public int BonusDamage { get; protected set; }
}