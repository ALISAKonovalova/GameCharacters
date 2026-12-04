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


// Тренировка
Console.WriteLine("\n--- Тренировка ---");
Training training = new Training(1, "Тяжелая тренировка", 50, 20);

// Успешный старт
Console.WriteLine($"Старт тренировки для Зейда: {training.TryStart(twohanded)}");
Console.WriteLine($"Тренировка: {training.GetInfo()}");
Console.WriteLine($"Опыт Зейда до завершения: {twohanded.Experience}");

// опытка завершить без назначения (или с другим персонажем - отказ)
Training badTraining = new Training(2, "Пустая тренировка", 10, 5);
Console.WriteLine($"Завершение без старта: {badTraining.TryFinish()}");

//Успешное завершение
Console.WriteLine($"Завершение тренировки: {training.TryFinish()}");
Console.WriteLine($"Опыт Зейда после завершения: {twohanded.Experience}");

//Отказ повтора
Console.WriteLine($"Повторное завершение: {training.TryFinish()}");
Console.WriteLine($"Опыт Зейда после повтора: {twohanded.Experience}");

GameCharacter? foundZeyd = squad.FindCharacterByName("Зейд");
if (foundZeyd != null) {
    Console.WriteLine($"\nНайден в отряде: {foundZeyd.Name}, его опыт: {foundZeyd.Experience}");
}