public class GameCharacter {
    public string Name;      // Имя 
    public string ClassType; // Класс (Двуручник, Маг, Лучник, Одноручник, Танк )
    public int Level { get; private set; }        // Уровень
    public int Endurance { get; private set; }    // Выносливость
    public int Health { get; private set; }       // Здоровье
    public int Strength { get; private set; }     // Сила
    public int Speed { get; private set; }        // Скорость
    public bool IsAlive { get; private set; }     // Жив 
    public int Experience { get; private set; }   // Опыт

    public GameCharacter(string name, string classType, int level, int endurance, int health, int strength, int speed) {
        Name = name;
        ClassType = classType;
        Level = level;
        Endurance = endurance;
        
        Health = health;
        if (Health < 0) Health = 0;
        if (Health == 0) IsAlive = false; else IsAlive = true;

        Strength = strength;
        Speed = speed;
        
        Experience = 0; 
    }

    // Метод получения урона
    public void TakeDamage(int damage) {
        if (damage <= 0) return;

        Health -= damage; 

        if (Health <= 0) {
            Health = 0;
            IsAlive = false;
        }
    }

    // Метод лечения
    public void Heal(int amount) {
        if (amount <= 0 || !IsAlive){
            return;
        }
        Health += amount; 
    }

    // Метод получения опыта
    public void GainExperience(int amount) {
        if (amount <= 0){
             return;
            }
        Experience += amount;
    }

    // Трата выносливости
    public void SpendEndurance(int amount) {
        if (amount <= 0) return;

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
        if (amount <= 0) return; 
        Endurance += amount; 
    }
}