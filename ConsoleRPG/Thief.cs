public class Thief : Character
{
    public Thief(int strength, int dexterity, int vitality, int intelligence, string name)
        : base(strength, dexterity, vitality, intelligence, name)
    {
        Dexterity += 3;
        Weapon = new Dagger(dexterity);
    }
}