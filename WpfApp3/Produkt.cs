using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp3
{
    public class Produkt
    {
        public string Nazwa {  get; set; }
        public bool Dostepnosc {  get; set; }
        public string Kategoria { get; set; }

        public Produkt(string nazwa, string kategoria)
        {
            Nazwa = nazwa;
            Kategoria = kategoria;
            Dostepnosc = true;
        }

        public Produkt(string nazwa, bool dostepnosc, string kategoria)
        {
            Nazwa = nazwa;
            Dostepnosc = dostepnosc;
            Kategoria = kategoria;
        }
    }
}
