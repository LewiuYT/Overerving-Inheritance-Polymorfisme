using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Bibliotheek_Systeem;

internal abstract class MediaItem {
    public string Title { get; set; }
    public string Publisher { get; set; }
    public int ReleaseYear { get; set; }

    public MediaItem(string title, string publisher, int releaseYear) {
        Title = title;
        Publisher = publisher;
        ReleaseYear = releaseYear;
    }
    public abstract void Borrow();
    public abstract void Return(User user);
}

