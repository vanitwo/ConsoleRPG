public class CharacterFactory
{
    public static Character CreateCharacter(string characterType, int strength, int dexterity, int vitality, int intelligence, string name)
    {
        switch (characterType.ToLower())
        {
            case "knight":
                return new Knight(strength, dexterity, vitality, intelligence, name);
            case "thief":
                return new Thief(strength, dexterity, vitality, intelligence, name);
            case "mage":
                return new Mage(strength, dexterity, vitality, intelligence, name);
            default:
                throw new ArgumentException("Invalid character type");
        }
    }
}