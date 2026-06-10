using System;
using System.Collections.Generic;
using System.Text;

namespace Bibliotheek_Systeem;

internal class User {
    public string Name { get; set; }
    public string Address { get; set; }
    public int[] AantalFysiekeObjectenUitgeleend { get; set; }
    public int[] AantalDigitaleObjectenUitgeleend { get; set; }
    public User(string naam, string adres, int[] aantalFysiekeObjectenUitgeleend, int[] aantalDigitaleObjectenUitgeleend) {
        Name = naam;
        Address = adres;
        AantalFysiekeObjectenUitgeleend = aantalFysiekeObjectenUitgeleend;
        AantalDigitaleObjectenUitgeleend = aantalDigitaleObjectenUitgeleend;
    }
}
