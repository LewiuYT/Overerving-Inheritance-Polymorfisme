using System;
using System.Collections.Generic;
using System.Text;

namespace VORMEN;

public abstract class Vorm {
    public double Afmeting { get; set; }
    public Vorm(double afmeting) {
        Afmeting = afmeting;
    }
    public abstract double BerekenOppervlakte();
    public abstract double BerekenOmtrek();
}
