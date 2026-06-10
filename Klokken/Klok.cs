using System;
using System.Collections.Generic;
using System.Text;

namespace Klokken;

public class Klok {
    public int Uren { get; set; }
    public int Minuten { get; set; }

    public Klok(int uren, int minuten) {
        Uren = uren;
        Minuten = minuten;
    }

    public virtual void ToonTijd() {
        Console.WriteLine($"{Uren}:{Minuten}");
    }
}
