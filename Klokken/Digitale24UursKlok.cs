using System;
using System.Collections.Generic;
using System.Text;

namespace Klokken;

public class Digitale24UursKlok : Klok {
    public Digitale24UursKlok(int uren, int minuten) : base(uren, minuten) { }

    public override void ToonTijd() {
        Console.WriteLine($"{Uren.ToString("D2")}:{Minuten.ToString("D2")}");
    }
}
