using System;
using System.Collections.Generic;
using System.Text;

namespace VORMEN;

public class Vierkant : Vorm {
    public Vierkant(double afmeting) : base(afmeting) {
    }

    public override double BerekenOppervlakte() {
        return Afmeting * Afmeting;
    }

    public override double BerekenOmtrek() {
        return 4 * Afmeting;
    }
}
