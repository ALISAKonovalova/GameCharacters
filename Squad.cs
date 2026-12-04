public class Squad {
    private List<GameCharacter> _characters = new List<GameCharacter>();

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
}