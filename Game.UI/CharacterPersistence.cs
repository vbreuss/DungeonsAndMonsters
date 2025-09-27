using System.IO;
using System.Text.Json;
using Game.Character;

namespace Game.UI
{
    public static class CharacterPersistence
    {
        private static readonly string FilePath = Path.Combine(
            System.Environment.GetFolderPath(System.Environment.SpecialFolder.LocalApplicationData),
            "DungeonsAndMonsters", "last_character.json");

        public static void Save(Krieger character)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            var json = JsonSerializer.Serialize(character);
            File.WriteAllText(FilePath, json);
        }

        public static Krieger? Load()
        {
            if (!File.Exists(FilePath)) return null;
            var json = File.ReadAllText(FilePath);
            return JsonSerializer.Deserialize<Krieger>(json);
        }
    }
}
