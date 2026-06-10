using System;
using System.Collections.Generic;
using System.Text;

namespace VOERTUIGEN;

internal class Fiets : Voertuig {
    public int AantalVersnellingen { get; set; }
    public bool Elektrisch { get; set; }

    public Fiets() { }
    public Fiets(string kleur, string merk, int aantalWielen, int aantalVersnellingen, bool elektrisch) : base(kleur, merk, aantalWielen) {
        AantalVersnellingen = aantalVersnellingen;
        Elektrisch = elektrisch;
    }
    public override string Starten() {
        string bericht = $"Je stapt op de {Merk} en begint te pedellen.";
        if (Elektrisch)
            bericht += " De trapondersteuning springt aan.";
        return bericht;
    }
}
