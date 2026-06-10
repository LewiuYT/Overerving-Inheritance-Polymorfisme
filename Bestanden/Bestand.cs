using System;
using System.Collections.Generic;
using System.Text;

namespace Bestanden;

public abstract class Bestand {
    public string BestandsNaam { get; set; }
    public int GrootteInKB { get; set; }

    public Bestand(string bestandsNaam, int grootteInKB) {
        BestandsNaam = bestandsNaam;
        GrootteInKB = grootteInKB;
    }

    public abstract void OpenBestand();
}