using System;
using System.Collections.Generic;
using System.Text;

namespace Klanten;

internal class ZakelijkeKlant : Klant {
    public string BTWNummer { get; set; }
    public ZakelijkeKlant(string klantnummer, string email, string btwNummer) : base(klantnummer, email) {
        BTWNummer = btwNummer;
    }
}
