using System;
using System.Collections.Generic;
using System.Text;

namespace Bestanden;

public class TekstBestand : Bestand {
    public int AantalWoorden { get; set; }

    public TekstBestand(string bestandsNaam, int grootteInKB, int aantalWoorden) : base(bestandsNaam, grootteInKB) {
        AantalWoorden = aantalWoorden;
    }

    public override void OpenBestand() {
        Console.WriteLine($"Kladblok openen... \n{BestandsNaam} ingeladen met {AantalWoorden} woorden.");
    }
}
