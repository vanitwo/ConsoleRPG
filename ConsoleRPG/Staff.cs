public class Staff : Weapon
{
    private readonly int baseStaffDamage = 15;

    public Staff(int strength)
    {
        DamageType = TypeOfDamage.Physical;
        BonusDamage = strength;
        Damage = baseStaffDamage + BonusDamage;
        BaseMagicDamage = 10;
    }
}