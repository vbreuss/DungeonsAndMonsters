namespace Game.Inventory;

public class Ausruestung
{
    public Waffe? AusgeruesteteWaffe { get; private set; }
    public Ruestung? AusgeruesteteRuestung { get; private set; }

    public void WaffeAnlegen(Waffe waffe) => AusgeruesteteWaffe = waffe;
    public void RuestungAnlegen(Ruestung ruestung) => AusgeruesteteRuestung = ruestung;
    public void WaffeAblegen() => AusgeruesteteWaffe = null;
    public void RuestungAblegen() => AusgeruesteteRuestung = null;
}
