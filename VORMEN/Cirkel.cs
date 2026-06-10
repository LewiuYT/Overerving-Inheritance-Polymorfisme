using System;
using System.Collections.Generic;
using System.Text;

namespace VORMEN;

internal class Cirkel : Vorm {
    public Cirkel(double afmeting) : base(afmeting) {
    }

    public override double BerekenOppervlakte() {
        return Math.PI * Afmeting * Afmeting;
    }

    public override double BerekenOmtrek() {
        return 2 * Math.PI * Afmeting;
    }
}
