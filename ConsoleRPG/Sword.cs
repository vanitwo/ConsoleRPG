public class Sword : Weapon
{
    private readonly int baseSwordDamage = 5;

    public Sword(int strength)
    {
        DamageType = TypeOfDamage.Physical;
        BonusDamage = strength;
        Damage = baseSwordDamage + BonusDamage;
    }
}