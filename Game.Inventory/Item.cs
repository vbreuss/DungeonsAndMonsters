using System;

namespace Game.Inventory;

public abstract class Item
{
    public string Name { get; }
    public ItemType Typ { get; }
    public double Gewicht { get; }

    protected Item(string name, ItemType typ, double gewicht)
    {
        Name = name;
        Typ = typ;
        Gewicht = gewicht;
    }

    public abstract void Benutzen(object ziel);
}
