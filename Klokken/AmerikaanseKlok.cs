using System;
using System.Collections.Generic;
using System.Text;

namespace Klokken;

public class AmerikaanseKlok : Klok {
    public AmerikaanseKlok(int uren, int minuten) : base(uren, minuten) { }

    public override void ToonTijd() {
        string periode = Uren >= 12 ? "PM" : "AM";
        int uren12 = Uren % 12;
        if (uren12 == 0) uren12 = 12;
        Console.WriteLine($"{uren12.ToString("D2")}:{Minuten.ToString("D2")} {periode}");
    }
}