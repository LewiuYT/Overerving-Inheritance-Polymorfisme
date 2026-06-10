using System;
using System.Collections.Generic;
using System.Text;

namespace Overerving__Inheritance____Polymorfisme;

internal class Medewerker {
    public int Id { get; set; }
    public string Naam { get; set; }
    public int MaandSalaris { get; set; }

    public Medewerker(int id, string naam, int maandSalaris) {
        Id = id;
        Naam = naam;
        MaandSalaris = maandSalaris;
    }
}

internal class Manager : Medewerker {
    public double Bonus { get; set; }
    public string Afdeling { get; set; }
    public Manager(int id, string naam, int maandSalaris, double bonus, string afdeling) : base(id, naam, maandSalaris) {
        Bonus = bonus;
        Afdeling = afdeling;
    }

    public void ToonInfoMedewerker() {
        Console.WriteLine($"Manager: {Naam}, Id: {Id}, Maandsalaris: {MaandSalaris}");
    }
    public void ToonInfoManager() {
        Console.WriteLine($"Manager: {Naam}, Id: {Id}, Maandsalaris: {MaandSalaris}, Bonus: {Bonus}, Afdeling: {Afdeling}");
    }
}

