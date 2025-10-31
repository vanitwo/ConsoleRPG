public abstract class Character
{
    private const int HEALTH_PER_VITALITY = 4;
    private const int MANA_PER_INTELLIGENCE = 4;

    public string Name { get; set; }
    public int Strength { get; protected set; }
    public int Dexterity { get; protected set; }
    public int Vitality { get; protected set; }
    public int Intelligence { get; protected set; }
    public int Health { get; set; }
    public int Mana { get; set; }
    public int Armor { get; protected set; }
    public int MagicArmor { get; protected set; }
    public Weapon Weapon { get; protected set; }
    public MagicSpell MagicSpell { get; protected set; }

    protected Character(int strength, int dexterity, int vitality, int intelligence, string name)
    {
        Name = name;
        Strength = strength;
        Dexterity = dexterity;
        Vitality = vitality;
        Intelligence = intelligence;
        Health = Vitality * HEALTH_PER_VITALITY;
        Mana = Intelligence * MANA_PER_INTELLIGENCE;
        Armor = Dexterity / 2;
        MagicArmor = Intelligence / 2;
    }

    public virtual bool CanUseMagicSpell()
    {
        return MagicSpell != null && Mana >= MagicSpell.ManaCost;
    }
}