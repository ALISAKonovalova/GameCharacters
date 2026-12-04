Console.WriteLine("\n>>> Мой собственный проект: Персонажи игры <<<");

GameCharacter twohanded = new GameCharacter("Зейд", "Двуручник", 1, 55, 100, 60, 45);
GameCharacter mage = new GameCharacter("Аделин", "Маг", 1, 40, 70, 40, 55);
GameCharacter tank = new GameCharacter("Деон", "Танк", 1, 60, 150, 60, 40);

// Создаем список персонажей и добавляем их туда

List<GameCharacter> characters = new List<GameCharacter>();
characters.Add(twohanded);
characters.Add(mage);
characters.Add(tank);

// Выводим карточки персонажей 
Console.WriteLine($"\nПерсонаж 1: {twohanded.Name}, Класс: {twohanded.ClassType}, Уровень: {twohanded.Level}, Здоровье: {twohanded.Health}, Выносливость: {twohanded.Endurance}, Жив: {twohanded.IsAlive}, Сила: {twohanded.Strength}, Скорость: {twohanded.Speed}");
Console.WriteLine($"Персонаж 2: {mage.Name}, Класс: {mage.ClassType}, Уровень: {mage.Level}, Здоровье: {mage.Health}, Выносливость: {mage.Endurance}, Жив: {mage.IsAlive}, Сила: {mage.Strength}, Скорость: {mage.Speed}");
Console.WriteLine($"Персонаж 3: {tank.Name}, Класс: {tank.ClassType}, Уровень: {tank.Level}, Здоровье: {tank.Health}, Выносливость: {tank.Endurance}, Жив: {tank.IsAlive}, Сила: {tank.Strength}, Скорость: {tank.Speed}");

//Выводим количество, первого и последнего
Console.WriteLine($"В отряде: {characters.Count} персонажей");
if (characters.Count > 0) {
    Console.WriteLine($"Первый: {characters[0].Name}");
    Console.WriteLine($"Последний: {characters[characters.Count - 1].Name}");
}

// Выводим сведения обо всех объектах одним foreach
Console.WriteLine("\n Список отряда ");
foreach (GameCharacter character in characters) {
    Console.WriteLine($"Имя: {character.Name}, Класс: {character.ClassType}, Здоровье: {character.Health}");
}

// Добавляем четвертого персонажа одной строкой
GameCharacter healer = new GameCharacter("Лира", "Целитель", 1, 60, 80, 30, 50);
characters.Add(healer);
Console.WriteLine($"\nПосле добавления Лиры в отряде: {characters.Count} персонажей");

// Подсчет персонажей с высоким здоровьем 
int strongCount = 0;
foreach (GameCharacter character in characters) {
    if (character.Health >= 100) {
        strongCount += 1;
    }
}
Console.WriteLine($"\nПерсонажей с высоким здоровьем (от 100): {strongCount}");

// Изменяем состояние одного объекта  
mage.TakeDamage(20);

Console.WriteLine("\n Проверка ссылок");
foreach (GameCharacter character in characters) {
    if (character.Name == "Аделин") {
        Console.WriteLine($"Здоровье Аделин через список после урона: {character.Health}");
    }
}