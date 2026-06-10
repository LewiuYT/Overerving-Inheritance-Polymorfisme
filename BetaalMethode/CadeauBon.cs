using System;
using System.Collections.Generic;
using System.Text;

namespace BetaalMethode;

internal class CadeauBon : BetaalMethode {
    public int BonNummer { get; set; }
    public CadeauBon(int bonNummer) {
        BonNummer = bonNummer;
    }
    public override void VoerBetalingUit(double bedrag) {
        Console.WriteLine($"Betaling van {bedrag} uitgevoerd met CadeauBon.");
    }
}
