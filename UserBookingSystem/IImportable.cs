using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserBookingSystem {
    internal interface IImportable<T> {
        T ImportFromCSV(string CSV);
        T ImportFromXML(string XML);
        T ImportFromCoustom(string Coustom);
        T ImportFromJSON(string JSON);
    }
}