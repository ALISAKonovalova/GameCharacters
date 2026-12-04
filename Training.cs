public class Training {
    public int Id { get; private set; }
    public string Title { get; private set; }
    public int RequiredEndurance { get; private set; }
    public int RewardExp { get; private set; }
    public GameCharacter? Trainee { get; private set; }
    public TrainingStatus Status { get; private set; }

    public Training(int id, string title, int requiredEndurance, int rewardExp) {
        Id = id;
        Title = title;
        RequiredEndurance = requiredEndurance;
        RewardExp = rewardExp;
        
        Trainee = null;
        Status = TrainingStatus.Open;
    }

    public bool TryStart(GameCharacter character) {
        if (Status != TrainingStatus.Open) return false;
        if (!character.IsAlive) return false;
        if (character.Endurance < RequiredEndurance) return false;

        Trainee = character;
        Status = TrainingStatus.Assigned;
        return true;
    }

    public bool TryFinish() {
        if (Status != TrainingStatus.Assigned) return false;

        GameCharacter? character = Trainee;
        if (character == null) return false;
        if (!character.IsAlive) return false;

        character.GainExperience(RewardExp);
        Status = TrainingStatus.Completed;
        return true;
    }

    public bool TryCancel() {
        if (Status != TrainingStatus.Open && Status != TrainingStatus.Assigned) return false;
        Status = TrainingStatus.Cancelled;
        return true;
    }

    public string GetStatusText() {
        switch (Status) {
            case TrainingStatus.Open: return "открыто";
            case TrainingStatus.Assigned: return "назначено";
            case TrainingStatus.Completed: return "выполнено";
            case TrainingStatus.Cancelled: return "отменено";
            default: return "неизвестно";
        }
    }

    public string GetInfo() {
        string name = "не назначен";
        if (Trainee != null) name = Trainee.Name;
        return $"Тренировка №{Id} «{Title}»: {GetStatusText()}, ученик {name}";
    }
}