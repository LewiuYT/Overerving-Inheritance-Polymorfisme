using VOERTUIGEN;

Auto auto = new Auto("rode", "BMW", 4, 250, 200);
Vliegtuig vliegtuig = new Vliegtuig("witte", "Boeing 737", 6, 900, 180);
Fiets fiets = new Fiets("blauwe", "Trek", 2, 21, false);
Fiets eFiets = new Fiets("zwarte", "Gazelle", 2, 7, true);

List<Voertuig> voertuigen = new List<Voertuig>() { auto, vliegtuig, fiets, eFiets };

foreach (Voertuig v in voertuigen) {
    Console.WriteLine(v.Starten());
    Console.WriteLine(v.Stoppen());
    Console.WriteLine();
}

Console.WriteLine($"Totaal aantal voertuigen aangemaakt: {Voertuig.AantalVoertuigen}");