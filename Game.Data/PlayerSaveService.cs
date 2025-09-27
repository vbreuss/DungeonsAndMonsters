using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using Game.Character;
using Game.Inventory;

namespace Game.Data
{
    public static class PlayerSaveService
    {
        private static readonly string SaveFilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "DungeonsAndMonsters", "player_save.json");

        private static readonly JsonSerializerOptions Options = new()
        {
            WriteIndented = true,
            IncludeFields = true,
            PropertyNameCaseInsensitive = true,
            Converters = {
                new JsonStringEnumConverter(),
                new ItemPolymorphicConverter()
            },
        };

        public static void SavePlayer(Krieger player)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(SaveFilePath)!);
            var json = JsonSerializer.Serialize(player, Options);
            File.WriteAllText(SaveFilePath, json);
        }

        public static Krieger? LoadPlayer()
        {
            if (!File.Exists(SaveFilePath)) return null;
            var json = File.ReadAllText(SaveFilePath);
            try
            {
                return JsonSerializer.Deserialize<Krieger>(json, Options)
                    ?? throw new InvalidOperationException("Deserialisierung des Spielers ergab null.");
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Fehler beim Laden des Spielers: " + ex.Message, ex);
            }
        }
    }

    // Polymorpher Converter für Item
    public class ItemPolymorphicConverter : JsonConverter<Item>
    {
        public override Item? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using var doc = JsonDocument.ParseValue(ref reader);
            var root = doc.RootElement;
            if (!root.TryGetProperty("Typ", out var typProp))
                throw new JsonException("Item-Typ nicht gefunden");
            var typ = typProp.GetString();
            return typ switch
            {
                "Waffe" => JsonSerializer.Deserialize<Waffe>(root.GetRawText(), options),
                "Ruestung" => JsonSerializer.Deserialize<Ruestung>(root.GetRawText(), options),
                _ => throw new JsonException($"Unbekannter Item-Typ: {typ}")
            };
        }
        public override void Write(Utf8JsonWriter writer, Item value, JsonSerializerOptions options)
        {
            JsonSerializer.Serialize(writer, (object)value, value.GetType(), options);
        }
    }
}
