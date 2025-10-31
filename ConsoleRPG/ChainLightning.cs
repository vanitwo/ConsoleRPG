public class ChainLightning : MagicSpell
{
    public ChainLightning(int intelligence, int baseMagicDamage)
    {
        ManaCost = 40;
        Damage = intelligence + baseMagicDamage;
        DamageType = TypeOfDamage.Magic;
        Name = "chain lightning";
    }
}