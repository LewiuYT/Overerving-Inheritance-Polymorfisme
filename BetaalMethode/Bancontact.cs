using System;
using System.Collections.Generic;
using System.Text;

namespace BetaalMethode;

internal class Bancontact : BetaalMethode {
    public int KaartNummer { get; set; }
    public Bancontact(int kaartNummer) {
        KaartNummer = kaartNummer;
    }
    public override void VoerBetalingUit(double bedrag) {
        Console.WriteLine($"Betaling van {bedrag} uitgevoerd met Bancontact.");
    }
}
