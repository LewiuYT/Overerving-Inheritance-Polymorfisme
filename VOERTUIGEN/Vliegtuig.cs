using System;
using System.Collections.Generic;
using System.Text;

namespace VOERTUIGEN;

internal class Vliegtuig : Voertuig {
    private readonly int _maxSnelheid;
    public int MaxSnelheid {
        get { return _maxSnelheid; }
    }
    private readonly int _zitplaatsen;
    public int Zitplaatsen {
        get { return _zitplaatsen; }
    }
    public Vliegtuig() : base() { }
    public Vliegtuig(string kleur, string merk, int aantalWielen, int maxSnelheid, int zitplaatsen) : base(kleur, merk, aantalWielen) {
        _maxSnelheid = maxSnelheid;
        _zitplaatsen = zitplaatsen;
    }
    public override string Starten() {
        return $"Nadat alle {_zitplaatsen} zijn bezet, stijgt de {Merk} op van de landingsbaan.";
    }
}
