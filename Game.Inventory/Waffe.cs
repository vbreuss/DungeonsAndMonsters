using System.Text.Json.Serialization;

namespace Game.Inventory;

public class Waffe : Item
{
    [JsonInclude]
    public int Angriffswert { get; private set; }

    [JsonConstructor]
    public Waffe(string name, int angriffswert, double gewicht)
        : base(name, ItemType.Waffe, gewicht)
    {
        Angriffswert = angriffswert;
    }

    public Waffe() : base() { }

    public override void Benutzen(object ziel) { /* Angriff implementieren */ }
}
