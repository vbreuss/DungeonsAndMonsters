namespace Game.Inventory;

public class Waffe : Item
{
    public int Angriffswert { get; }
    public Waffe(string name, int angriffswert, double gewicht)
        : base(name, ItemType.Waffe, gewicht)
    {
        Angriffswert = angriffswert;
    }
    public override void Benutzen(object ziel) { /* Angriff implementieren */ }
}
