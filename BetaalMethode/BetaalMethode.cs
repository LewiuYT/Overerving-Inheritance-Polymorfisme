using System;
using System.Collections.Generic;
using System.Text;

namespace BetaalMethode;

internal class BetaalMethode {

    public virtual void VoerBetalingUit(double bedrag) {
        Console.WriteLine($"Betaling van {bedrag} uitgevoerd.");
    }

}
