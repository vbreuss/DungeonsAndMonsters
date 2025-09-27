using System;
using System.Text.Json.Serialization;

namespace Game.Inventory;

public abstract class Item
{
    [JsonInclude]
    public string Name { get; private set; }
    [JsonInclude]
    public ItemType Typ { get; private set; }
    [JsonInclude]
    public double Gewicht { get; private set; }

    protected Item(string name, ItemType typ, double gewicht)
    {
        Name = name;
        Typ = typ;
        Gewicht = gewicht;
    }

    // Parameterloser Konstruktor für Deserialisierung
    protected Item() { }

    public abstract void Benutzen(object ziel);
}
