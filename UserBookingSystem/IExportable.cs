using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserBookingSystem {
    internal interface IExportable {
        string ToString();
        string ToCustom();
        string ToXML();
        string ToJSON();
        string ToCSV();
    }
}