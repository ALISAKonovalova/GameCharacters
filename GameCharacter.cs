public class GameCharacter {
    public string Name;      // Имя 
    public string ClassType; // Класс (Двуручник, Маг, Лучник, Одноручник, Танк )
    public int Level;        // Уровень
    public int  Endurance;   //Выносливость
    public bool IsAlive;     // Жив ли персонаж (доп. задание)
    public int  Strength;   //Сила
    public int  Speed;   //Скорость

    public GameCharacter(string name, string classType, int level, int endurance, int  strength, int  speed) {
        Name = name;
        ClassType = classType;
        Level = level;
        Endurance = endurance;
        Strength = strength;
        Speed = speed;
        IsAlive = true; // По умолчанию все созданные персонажи живы
    }
}