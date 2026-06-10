using System;
using System.Collections.Generic;
using System.Text;

namespace Bestanden;

public class Afbeelding : Bestand {
    public int Breedte { get; set; }
    public int Hoogte { get; set; }

    public Afbeelding(string bestandsNaam, int grootteInKB, int breedte, int hoogte)
        : base(bestandsNaam, grootteInKB) {
        Breedte = breedte;
        Hoogte = hoogte;
    }
    public override void OpenBestand() {
        Console.WriteLine($"Fotogalerij openen... \nToont afbeelding {BestandsNaam} op resolutie {Breedte}x{Hoogte}.");
    }
}