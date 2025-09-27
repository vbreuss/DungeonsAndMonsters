using System.Text.Json.Serialization;

namespace Game.Inventory;

public class Ruestung : Item
{
    [JsonInclude]
    public int Verteidigungswert { get; private set; }

    [JsonConstructor]
    public Ruestung(string name, int verteidigungswert, double gewicht)
        : base(name, ItemType.Ruestung, gewicht)
    {
        Verteidigungswert = verteidigungswert;
    }

    public Ruestung() : base() { }

    public override void Benutzen(object ziel) { /* Verteidigung implementieren */ }
}
