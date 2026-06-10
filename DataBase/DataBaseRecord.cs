using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace DataBase;

public class DatabaseRecord {
    public DateTime AanmaakDatum { get; set; }
    protected string ConnectionString { get; set; }

    public DatabaseRecord() {
        AanmaakDatum = DateTime.Now;
        ConnectionString = "Server=myServerAddress;Database=myData;";
    }
}