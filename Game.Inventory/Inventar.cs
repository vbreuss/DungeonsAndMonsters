using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Game.Inventory;

public class Inventar
{
    [JsonInclude]
    public List<Item> Items { get; private set; } = new();
    [JsonInclude]
    public double MaxGewicht { get; private set; }
    [JsonIgnore]
    public double AktuellesGewicht => BerechneGesamtgewicht();

    [JsonConstructor]
    public Inventar(List<Item> items, double maxGewicht)
    {
        Items = items ?? new List<Item>();
        MaxGewicht = maxGewicht;
    }

    public Inventar(double maxGewicht)
    {
        MaxGewicht = maxGewicht;
        Items = new List<Item>();
    }

    public bool Hinzufuegen(Item item)
    {
        if (AktuellesGewicht + item.Gewicht > MaxGewicht) return false;
        Items.Add(item);
        return true;
    }

    public bool Entfernen(Item item) => Items.Remove(item);

    private double BerechneGesamtgewicht()
    {
        double summe = 0;
        foreach (var item in Items) summe += item.Gewicht;
        return summe;
    }
}
