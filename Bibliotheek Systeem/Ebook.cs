using System;
using System.Collections.Generic;
using System.Text;

namespace Bibliotheek_Systeem;

internal class Ebook : DigitaalObject {
    public Ebook(string downloadUrl, string title, string publisher, int releaseYear, string aviableLicenses) :
                 base(downloadUrl, title, publisher, releaseYear, aviableLicenses) {

    }

    public override void Borrow() {

    }
    public override void Return(User user) {

    }

}
