Console.WriteLine("\n>>> Мой собственный проект: Персонажи игры <<<");

GameCharacter twohanded = new GameCharacter("Зейд", "Двуручник", 1, 55, 100, 60, 45);
GameCharacter mage = new GameCharacter("Аделин", "Маг", 1, 40, 70, 40, 55);

Squad squad = new Squad("Отряд героев");
squad.AddCharacter(twohanded);
squad.AddCharacter(mage);

// Создаем тренировки
squad.AddTraining(new Training(1, "Тяжелая тренировка", 50, 20));
squad.AddTraining(new Training(2, "Магическая практика", 30, 15));

// 1. Успешный старт
Console.WriteLine($"Старт №1 для Зейда: {squad.StartTraining(1, "Зейд")}");

// 2. Отказ
Console.WriteLine($"Старт №2 для Зейда: {squad.StartTraining(2, "Зейд")}");

// 3. Отмена
Console.WriteLine($"Отмена №1: {squad.CancelTraining(1)}");

//
Console.WriteLine($"Старт №2 для Зейда: {squad.StartTraining(2, "Зейд")}");

//Завершение 
Console.WriteLine($"Завершение №2: {squad.FinishTraining(2)}");
Console.WriteLine($"Опыт Зейда: {twohanded.Experience}");

// Вывод карточек
Console.WriteLine();
Console.WriteLine(squad.FindTraining(1)?.GetInfo());
Console.WriteLine(squad.FindTraining(2)?.GetInfo());