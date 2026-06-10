using System;
using System.Collections.Generic;
using System.Text;

namespace VOERTUIGEN;

internal class Auto : Voertuig {
    private readonly int _maxSnelheid;
    public int MaxSnelheid {
        get { return _maxSnelheid; }
    }
    private readonly int _vermogen;
    public int Vermogen {
        get { return _vermogen; }
    }
    public Auto() : base() {}
    public Auto(string kleur, string merk, int aantalWielen, int maxSnelheid, int vermogen) : base(kleur, merk, aantalWielen) {
        _maxSnelheid = maxSnelheid;
        _vermogen = vermogen;
    }
    public override string Starten() {
        return $"De {Merk} in het {Kleur} vertrekt met {AantalWielen} scheurende banden.";
    }
}
