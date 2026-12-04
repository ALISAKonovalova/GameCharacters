Console.WriteLine("\n>>> Мой собственный проект: Персонажи игры <<<");

// Создаем персонажей
GameCharacter twohanded = new GameCharacter("Зейд", "Двуручник", 1, 55, 100, 60, 45);
GameCharacter mage = new GameCharacter("Аделин", "Маг", 1, 40, 70, 40, 55);
GameCharacter tank = new GameCharacter("Деон", "Танк", 1, 60, 150, 60, 40);

Squad squad = new Squad("Отряд героев");

Console.WriteLine($"Принят Зейд: {squad.AddCharacter(twohanded)}");
Console.WriteLine($"Принята Аделин: {squad.AddCharacter(mage)}");
Console.WriteLine($"Принят Деон: {squad.AddCharacter(tank)}");

// отказ повтора
GameCharacter twin = new GameCharacter("  зейд  ", "Клон", 1, 50, 100, 50, 50);
Console.WriteLine($"Принят клон Зейда: {squad.AddCharacter(twin)}");

// поиск
GameCharacter? found = squad.FindCharacterByName(" аДеЛиН ");
if (found != null) {
    Console.WriteLine($"Найден по запросу: {found.Name}");
} else {
    Console.WriteLine("Не найден.");
}

GameCharacter? notFound = squad.FindCharacterByName("Неизвестный");
if (notFound != null) {
    Console.WriteLine($"Найден: {notFound.Name}");
} else {
    Console.WriteLine("Персонаж 'Неизвестный' не найден.");
}


// удаление
Console.WriteLine($"Удалена Аделин: {squad.RemoveCharacter("Аделин")}");
Console.WriteLine($"Участников после удаления: {squad.MemberCount}");


// вывод копии списка
List<GameCharacter> members = squad.GetMembers();
Console.WriteLine("\n--- Список отряда ---");
foreach (GameCharacter character in members) {
    Console.WriteLine($"Имя: {character.Name}, Здоровье: {character.Health}");
}

Console.WriteLine($"\nЗдоровых (от 100): {squad.CountHealthy(100)}");