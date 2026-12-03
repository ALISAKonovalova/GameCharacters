Console.WriteLine("\n>>> Мой собственный проект: Персонажи игры <<<");

GameCharacter twohanded = new GameCharacter("Зейд", "Двуручник", 1, 55, 100, 60, 45);
GameCharacter mage = new GameCharacter("Аделин", "Маг", 1, 40, 70, 40, 55);
GameCharacter tank = new GameCharacter("Деон", "Танк", 1, 60, 150, 60, 40);

mage.IsAlive = false;
mage.Health = 0; 

// Выводим карточки персонажей 
Console.WriteLine($"\nПерсонаж 1: {twohanded.Name}, Класс: {twohanded.ClassType}, Уровень: {twohanded.Level}, Здоровье: {twohanded.Health}, Выносливость: {twohanded.Endurance}, Жив: {twohanded.IsAlive}, Сила: {twohanded.Strength}, Скорость: {twohanded.Speed}");
Console.WriteLine($"Персонаж 2: {mage.Name}, Класс: {mage.ClassType}, Уровень: {mage.Level}, Здоровье: {mage.Health}, Выносливость: {mage.Endurance}, Жив: {mage.IsAlive}, Сила: {mage.Strength}, Скорость: {mage.Speed}");
Console.WriteLine($"Персонаж 3: {tank.Name}, Класс: {tank.ClassType}, Уровень: {tank.Level}, Здоровье: {tank.Health}, Выносливость: {tank.Endurance}, Жив: {tank.IsAlive}, Сила: {tank.Strength}, Скорость: {tank.Speed}");

Console.WriteLine("\n--- Проверка методов ---");

//  Проверка урона
Console.WriteLine($"\nЗдоровье Зейда до урона: {twohanded.Health}");
twohanded.TakeDamage(30); 
Console.WriteLine($"Здоровье Зейда после урона (30): {twohanded.Health}");

//  Проверка лечения
twohanded.Heal(10); 
Console.WriteLine($"Здоровье Зейда после лечения (+10): {twohanded.Health}");

// Проверка  потери выносливости
Console.WriteLine($"\nВыносливость Зейда до траты: {twohanded.Endurance}");
twohanded.SpendEndurance(55); 
Console.WriteLine($"Выносливость Зейда после траты (55): {twohanded.Endurance}");

// Проверка восстановления выносливости
twohanded.RestoreEndurance(20); 
Console.WriteLine($"Выносливость Зейда после отдыха (+20): {twohanded.Endurance}");

//  Проверка недопустимого действия 
twohanded.RestoreEndurance(-5); 
Console.WriteLine($"Выносливость Зейда после попытки (-5): {twohanded.Endurance}");