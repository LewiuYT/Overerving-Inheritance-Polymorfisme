using System;
using System.Collections.Generic;
using System.Text;

namespace Producten_Supermarkt;

internal abstract class Product {

    private int _id;
    public int Id {
        get { return _id; }
        set {
            if (value < 0) {
                throw new ArgumentException("Id mag niet negatief zijn.");
            }
            _id = value;
        }
    }

    private double _prijs;
    public double Prijs {
        get { return _prijs; }
        set {
            if (value < 0) {
                throw new ArgumentException("Prijs mag niet negatief zijn.");
            }
            _prijs = value;
        }
    }

    public string Merk { get; set; }
    public int Voorraad { get; set; }
    public DateTime HoudBaarheidsDatum { get; set; }
    public Product(string merk, double prijs, int voorraad, DateTime houdBaarheidsDatum) {
        Merk = merk;
        Prijs = prijs;
        Voorraad = voorraad;
        HoudBaarheidsDatum = houdBaarheidsDatum;
    }
    public abstract void 
}
