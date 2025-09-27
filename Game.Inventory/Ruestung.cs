namespace Game.Inventory;

public class Ruestung : Item
{
    public int Verteidigungswert { get; }
    public Ruestung(string name, int verteidigungswert, double gewicht)
        : base(name, ItemType.Ruestung, gewicht)
    {
        Verteidigungswert = verteidigungswert;
    }
    public override void Benutzen(object ziel) { /* Verteidigung implementieren */ }
}
