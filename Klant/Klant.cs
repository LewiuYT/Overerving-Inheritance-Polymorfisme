using System;
using System.Collections.Generic;
using System.Text;

namespace Klanten;

internal class Klant {
    public string KlantNummer { get; set; }
    public string Email { get; set; }
    public Klant(string klantnummer, string email) {
        KlantNummer = klantnummer;
        Email = email;
    }
}
