using static System.Net.Mime.MediaTypeNames;

public class ConsoleCombatLogger
{
    public void LogAttack(Character attacker, Character target, string attackName, int damage)
    {
        Console.WriteLine($"{attacker.Name} attacks {target.Name} with {attackName}" +
            $" for {damage} damage");
    }

    public void LogTakenDamage(Character target, int damage)
    {
        Console.WriteLine($"{target.Name} {damage} damage " +
            $"and has {target.Health} HP left!");
    }

    public void LogDeath(Character character)
    {
        Console.WriteLine($"{character.Name} has been defeated!");
    }

    public void LogMessage(string message)
    {
        Console.WriteLine(message);
    }
}