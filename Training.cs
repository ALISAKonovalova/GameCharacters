public class Training {
    public int Id { get; private set; }
    public string Title { get; private set; }
    public int RequiredEndurance { get; private set; }
    public int RewardExp { get; private set; }
    public GameCharacter? Trainee { get; private set; }
    public bool IsCompleted { get; private set; }

    public Training(int id, string title, int requiredEndurance, int rewardExp) {
        Id = id;
        Title = title;
        RequiredEndurance = requiredEndurance;
        RewardExp = rewardExp;
        
        Trainee = null;
        IsCompleted = false;
    }

    // Начало тренировки
    public bool TryStart(GameCharacter character) {
        if (IsCompleted) {
            return false;
        }
        if (Trainee != null) {
            return false;
        }
        if (!character.IsAlive) {
            return false;
        }
        if (character.Endurance < RequiredEndurance) { 
            return false;
        }

        Trainee = character;
        return true;
    }

    // Завершение тренировки 
    public bool TryFinish() {
        if (IsCompleted) { 
            return false;
        }
        
        GameCharacter? character = Trainee;
        if (character == null) { 
            return false;
        }
        if (!character.IsAlive) {
            return false;
        }

        character.GainExperience(RewardExp);
        IsCompleted = true;
        return true;
    }

    // Карточка тренировки
    public string GetInfo() {
        string name = "не назначен";
        if (Trainee != null) {
            name = Trainee.Name;
        }

        string done = IsCompleted ? "да" : "нет";
        return $"Тренировка №{Id} «{Title}»: ученик {name}, завершена: {done}";
    }
}