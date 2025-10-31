public class BattleSystem
{
    private readonly ConsoleCombatLogger _logger;

    public BattleSystem(ConsoleCombatLogger logger)
    {
        _logger = logger;
    }

    public void PerformAttack(Character attacker, List<Character> enemies)
    {
        if (attacker.CanUseMagicSpell())
        {
            PerformMagicAttack(attacker, enemies);
        }
        else
        {
            PerformWeaponAttack(attacker, enemies);
        }
    }

    private void PerformWeaponAttack(Character attacker, List<Character> enemies)
    {
        var target = SelectTarget(enemies);
        if (target == null) return;

        int damage = CalculateWeaponDamage(attacker, target);
        ApplyDamage(attacker, target, damage, attacker.Weapon.GetType().Name.ToLower());

        if (target.Health <= 0)
        {
            enemies.Remove(target);
        }
    }

    private void PerformMagicAttack(Character attacker, List<Character> enemies)
    {
        attacker.Mana -= attacker.MagicSpell.ManaCost;

        foreach (var enemy in enemies.ToArray())
        {
            int damage = CalculateMagicDamage(attacker, enemy);
            ApplyDamage(attacker, enemy, damage, attacker.MagicSpell.Name);

            if (enemy.Health <= 0)
            {
                enemies.Remove(enemy);
            }
        }
    }

    private Character SelectTarget(List<Character> enemies)
    {
        if (enemies.Count == 0) return null;
        return enemies.OrderBy(e => e.Health + e.Armor).First();
    }

    private int CalculateWeaponDamage(Character attacker, Character target)
    {
        int damage = attacker.Weapon.Damage - target.Armor - target.Dexterity;
        return Math.Max(0, damage);
    }

    private int CalculateMagicDamage(Character attacker, Character target)
    {
        int damage = attacker.MagicSpell.Damage - target.MagicArmor - target.Intelligence;
        return Math.Max(0, damage);
    }

    private void ApplyDamage(Character attacker, Character target, int damage, string attackName)
    {
        target.Health = Math.Max(0, target.Health - damage);

        _logger.LogAttack(attacker, target, attackName, damage);
        _logger.LogTakenDamage(target, damage);        

        if (target.Health == 0)
        {
            _logger.LogDeath(target);
        }
    }
}