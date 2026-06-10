using System;
using System.Collections.Generic;
using System.Text;

namespace VOERTUIGEN;

internal abstract class Voertuig {
    public string Kleur { get; set; }

    public string Merk { 
        get { return _merk; }
    }
    private readonly string _merk;
    public int AantalWielen { 
        get { return _aantalWielen; }
    }
    private readonly int _aantalWielen;
    private static int _aantalVoertuigen = 0;
    public static int AantalVoertuigen {
        get { return _aantalVoertuigen; }
    }
    public Voertuig() {
        _aantalVoertuigen++;
    }
    public Voertuig(string kleur, string merk, int aantalWielen) {
        Kleur = kleur;
        _merk = merk;
        _aantalWielen = aantalWielen;
        _aantalVoertuigen++;
    }
    public abstract string Starten();
    public string Stoppen() {
        return $"De {Merk} stopt.";
    }
}
