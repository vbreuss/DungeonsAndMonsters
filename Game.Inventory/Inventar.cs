using System.Collections.Generic;

namespace Game.Inventory;

public class Inventar
{
    private readonly List<Item> _items = new();
    public double MaxGewicht { get; }
    public IReadOnlyList<Item> Items => _items.AsReadOnly();
    public double AktuellesGewicht => BerechneGesamtgewicht();

    public Inventar(double maxGewicht)
    {
        MaxGewicht = maxGewicht;
    }

    public bool Hinzufuegen(Item item)
    {
        if (AktuellesGewicht + item.Gewicht > MaxGewicht) return false;
        _items.Add(item);
        return true;
    }

    public bool Entfernen(Item item) => _items.Remove(item);

    private double BerechneGesamtgewicht()
    {
        double summe = 0;
        foreach (var item in _items) summe += item.Gewicht;
        return summe;
    }
}
