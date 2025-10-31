public class Knight : Character
{
    public Knight(int strength, int dexterity, int vitality, int intelligence, string name)
        : base(strength, dexterity, vitality, intelligence, name)
    {
        Health += 15;
        Strength += 2;
        Armor += 2;
        Weapon = new Sword(strength);
    }
}