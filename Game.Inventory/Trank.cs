using System;

namespace Game.Inventory;

public class Trank : Item
{
    public Action<object> Effekt { get; }
    public Trank(string name, double gewicht, Action<object> effekt)
        : base(name, ItemType.Trank, gewicht)
    {
        Effekt = effekt;
    }
    public override void Benutzen(object ziel) => Effekt(ziel);
}
