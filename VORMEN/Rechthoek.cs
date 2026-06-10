using System;
using System.Collections.Generic;
using System.Text;

namespace VORMEN;

public class Rechthoek : Vorm {
    public double Afmeting2 { get; set; }
    public Rechthoek(double breedte, double hoogte) : base(breedte) {
        Afmeting2 = hoogte;
        }

    public override double BerekenOppervlakte() {
        return Afmeting * Afmeting2;
        }

    public override double BerekenOmtrek() {
        return 2 * (Afmeting + Afmeting2);
        }
 }
