using System;
using System.Collections.Generic;
using System.Text;

namespace DataBase;

public class GebruikersRecord : DatabaseRecord {
    public string Username { get; set; }

    public GebruikersRecord(string username) {
        Username = username;
    }

    public void SaveToDatabase() {
        Console.WriteLine($"Data voor {Username} wordt opgeslagen met connectie: {ConnectionString}");
    }   
}