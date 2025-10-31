public class Mage : Character
{
    public Mage(int strength, int dexterity, int vitality, int intelligence, string name)
        : base(strength, dexterity, vitality, intelligence, name)
    {
        Intelligence += 5;
        Mana += 25;
        MagicArmor = Intelligence / 2 + 2;
        Weapon = new Staff(strength);
        MagicSpell = new ChainLightning(intelligence, (Weapon as Staff).BaseMagicDamage);
    }
}