using System;
using System.Collections.Generic;
using System.Text;

namespace Bibliotheek_Systeem;

internal abstract class FysiekObject : MediaItem {
    public int Stock { get; set; }
    public int LoanTimes { get; set; }
    public FysiekObject(int stock, int loanTimes, string title, string publisher, int releaseYear) : 
                        base(title, publisher, releaseYear) {

        Stock = stock;
        LoanTimes = loanTimes;
    }
}
