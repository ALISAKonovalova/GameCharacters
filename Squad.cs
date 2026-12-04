public class Squad {
    private List<GameCharacter> _characters = new List<GameCharacter>();
    private List<Training> _trainings = new List<Training>(); 

    public string Name { get; private set; }

    public int MemberCount {
        get { return _characters.Count; }
    }

    public Squad(string name) {
        Name = name;
    }

    public bool AddCharacter(GameCharacter character) {
        if (FindCharacterByName(character.Name) != null) {
            return false; 
        }
        _characters.Add(character);
        return true;
    }

    public GameCharacter? FindCharacterByName(string name) {
        if (string.IsNullOrWhiteSpace(name)) {
            return null;
        }

        string searchName = name.Trim();

        foreach (GameCharacter character in _characters) {
            if (string.Equals(character.Name, searchName, StringComparison.OrdinalIgnoreCase)) {
                return character;
            }
        }
        return null;
    }

    public bool RemoveCharacter(string name) {
        GameCharacter? character = FindCharacterByName(name);
        if (character == null) {
            return false;
        }
        return _characters.Remove(character);
    }

    public List<GameCharacter> GetMembers() {
        List<GameCharacter> result = new List<GameCharacter>();
        foreach (GameCharacter character in _characters) {
            result.Add(character);
        }
        return result;
    }

    public int CountHealthy(int minimum) {
        int count = 0;
        foreach (GameCharacter character in _characters) {
            if (character.Health >= minimum) {
                count += 1;
            }
        }
        return count;
    }

    public bool AddTraining(Training training) {
        if (training.Status != TrainingStatus.Open) return false;
        foreach (Training t in _trainings) {
            if (t.Id == training.Id) return false;
        }
        _trainings.Add(training);
        return true;
    }

    public bool IsBusy(GameCharacter character) {
        foreach (Training training in _trainings) {
            if (training.Status == TrainingStatus.Assigned && training.Trainee == character) {
                return true;
            }
        }
        return false;
    }

    public bool StartTraining(int trainingId, string characterName) {
        Training? training = FindTraining(trainingId);
        if (training == null) return false;

        GameCharacter? character = FindCharacterByName(characterName);
        if (character == null) return false;

        if (IsBusy(character)) return false; 

        return training.TryStart(character);
    }

    public bool FinishTraining(int trainingId) {
        Training? training = FindTraining(trainingId);
        if (training == null) return false;
        return training.TryFinish();
    }

    public bool CancelTraining(int trainingId) {
        Training? training = FindTraining(trainingId);
        if (training == null) return false;
        return training.TryCancel();
    }

    public Training? FindTraining(int trainingId) {
        foreach (Training training in _trainings) {
            if (training.Id == trainingId) return training;
        }
        return null;
    }
}