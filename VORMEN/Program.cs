using VORMEN;

List<Vorm> vormen = new List<Vorm>() {
    new Vierkant(5),
    new Vierkant(8),
    new Rechthoek(4, 7),
    new Rechthoek(10, 3),
    new Cirkel(6),
    new Cirkel(2.5)
};

foreach (Vorm vorm in vormen) {
    Console.WriteLine($"--- {vorm.GetType().Name} ---");
    Console.WriteLine($"Oppervlakte : {vorm.BerekenOppervlakte():F2}");
    Console.WriteLine($"Omtrek      : {vorm.BerekenOmtrek():F2}");
    Console.WriteLine();
}