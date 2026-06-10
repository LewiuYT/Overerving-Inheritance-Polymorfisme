using System;
using System.Collections.Generic;
using System.Text;

namespace Bibliotheek_Systeem;

internal abstract class DigitaalObject : MediaItem {
    public string DownloadUrl { get; set; }
    public string AvialableLicenses { get; set; }
    public DigitaalObject(string downloadUrl, string title, string publisher, int releaseYear, string aviableLicenses) : base(title, publisher, releaseYear) {
        DownloadUrl = downloadUrl;
        AvialableLicenses = aviableLicenses;
    }
}
