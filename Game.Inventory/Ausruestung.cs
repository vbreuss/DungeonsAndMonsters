using System.Text.Json.Serialization;

namespace Game.Inventory;

public class Ausruestung
{
    [JsonInclude]
    public Waffe? AusgeruesteteWaffe { get; private set; }
    [JsonInclude]
    public Ruestung? AusgeruesteteRuestung { get; private set; }

    [JsonConstructor]
    public Ausruestung(Waffe? ausgeruesteteWaffe, Ruestung? ausgeruesteteRuestung)
    {
        AusgeruesteteWaffe = ausgeruesteteWaffe;
        AusgeruesteteRuestung = ausgeruesteteRuestung;
    }

    public Ausruestung() { }

    public void WaffeAnlegen(Waffe waffe) => AusgeruesteteWaffe = waffe;
    public void RuestungAnlegen(Ruestung ruestung) => AusgeruesteteRuestung = ruestung;
    public void WaffeAblegen() => AusgeruesteteWaffe = null;
    public void RuestungAblegen() => AusgeruesteteRuestung = null;
}
