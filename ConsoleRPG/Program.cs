var heroes = new List<Character>
        {
            CharacterFactory.CreateCharacter("Knight", 10, 6, 8, 2, "Сэр Гаррик"),
            CharacterFactory.CreateCharacter("Thief", 6, 12, 6, 4, "Лира Теневой Клинок"),
            CharacterFactory.CreateCharacter("Mage", 4, 5, 6, 14, "Элиандра")
        };


var enemies = new List<Character>
        {
            CharacterFactory.CreateCharacter("Knight", 9, 5, 9, 1, "Чёрный Рыцарь"),
            CharacterFactory.CreateCharacter("Thief", 7, 11, 5, 3, "Крыса-Убийца"),
            CharacterFactory.CreateCharacter("Mage", 3, 4, 5, 12, "Злокозненный Колдун")
        };


var logger = new ConsoleCombatLogger();
var battle = new BattleSystem(logger);
var turn = 1;

// Поочерёдные ходы: сначала герои, потом враги
while (heroes.Count > 0 && enemies.Count > 0)
{
    Console.WriteLine($"\n>>> ХОД {turn} <<<");

    // Ход героев
    foreach (var hero in heroes.ToList())
    {
        if (enemies.Count == 0) break;
        battle.PerformAttack(hero, enemies);
        Console.WriteLine();
    }

    if (enemies.Count == 0) break;

    // Ход врагов
    foreach (var enemy in enemies.ToList())
    {
        if (heroes.Count == 0) break;
        battle.PerformAttack(enemy, heroes);
        Console.WriteLine();
    }

    turn++;
}
