public class GameCharacter {
    public string Name;      // Имя 
    public string ClassType; // Класс (Двуручник, Маг, Лучник, Одноручник, Танк )
    public int Level;        // Уровень
    public int  Endurance;   //Выносливость
    public bool IsAlive;     // Жив ли персонаж (доп. задание)
    public int  Strength;   //Сила
    public int  Speed;   //Скорость
    public int Health;       // Здоровье

    public GameCharacter(string name, string classType, int level, int endurance, int  strength, int  speed, int health) {
        Name = name;
        ClassType = classType;
        Level = level;
        Endurance = endurance;
        Health = health;
        Strength = strength;
        Speed = speed;
        IsAlive = true; 
    }

    // Метод получения урона
     public void TakeDamage(int damage) {
        if (damage <= 0) {
            return; 
        }

        Health -= damage; 

        if (Health < 0) {
            Health = 0;
        }

        if (Health == 0) {
            IsAlive = false;
        }
    }

    // метод лечения
    public void Heal(int amount) {
        if (amount <= 0) {
            return;
        }

        Health += amount; 

    }

    // Выносливость персонажа
    public void SpendEndurance(int amount) {
        if (amount <= 0) {
            return;
        }

        Endurance -= amount; 


        if (Endurance < 0) {
            Endurance = 0;
        }

        if (Endurance == 0) {
            Console.WriteLine($"{Name} устал! Выносливость на нуле.");
        }
    }

    // Восстановление выносливости
    public void RestoreEndurance(int amount) {
        if (amount <= 0) {
            return; 
        }
        Endurance += amount; 
    }
}