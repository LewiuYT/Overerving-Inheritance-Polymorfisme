using System;
using System.Collections.Generic;
using System.Text;

namespace Bibliotheek_Systeem;

internal class PaperBackBook : FysiekObject {
    public int loanTimes = 21;
    public PaperBackBook(int stock, int loanTimes, string title, string publisher, int releaseYear) : 
                         base(stock, loanTimes, title, publisher, releaseYear) {
        if (stock == 0) {
            throw new ArgumentException("There are no copies available for borrowing.");
        }
        if (loanTimes == 0) {
            throw new ArgumentException("It's time to return the book.");
        }
        loanTimes = 21;
    }
    public override void Borrow() {

    }
    public override void Return(User user) {

            }
}
