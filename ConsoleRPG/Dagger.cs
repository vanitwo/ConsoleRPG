public class Dagger : Weapon
{
    private readonly int baseDaggerDamage = 4;

    public Dagger(int dexterity)
    {
        DamageType = TypeOfDamage.Physical;
        BonusDamage = dexterity;
        Damage = baseDaggerDamage + BonusDamage;
    }
}