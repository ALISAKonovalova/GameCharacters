Console.WriteLine("\n>>> Мой собственный проект: Персонажи игры <<<");

GameCharacter twohanded = new GameCharacter("Зейд", "Двуручник", 1, 55, 60, 45);
GameCharacter mage = new GameCharacter("Аделин", "Маг", 1, 40, 40, 55);
GameCharacter tank = new GameCharacter("Деон", "Танк", 1, 60, 60,40);

// Проверяем независимость убиваем мага
mage.IsAlive = false;

Console.WriteLine($"Персонаж 1: {twohanded.Name}, Класс: {twohanded.ClassType}, Уровень: {twohanded.Level}, Выносливость: {twohanded.Endurance}, Жив: {twohanded.IsAlive}, Сила:{twohanded.Strength}, Скорость:{twohanded.Speed}");
Console.WriteLine($"Персонаж 2: {mage.Name}, Класс: {mage.ClassType}, Уровень: {mage.Level}, Выносливость: {mage.Endurance}, Жив: {mage.IsAlive}, Сила:{mage.Strength}, Скорость:{mage.Speed}");
Console.WriteLine($"Персонаж 3: {tank.Name}, Класс: {tank.ClassType}, Уровень: {tank.Level}, Выносливость: {tank.Endurance}, Жив: {tank.IsAlive}, Сила:{tank.Strength}, Скорость:{tank.Speed}");