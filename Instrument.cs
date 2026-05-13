using System;
using System.Collections.Generic;
using System.Text;

namespace MuusikaPood
{
    class Instrument : Toode
    {
        public string Bränd { get; set; }
        public string Materjal { get; set; }

        public Instrument(string nimi, double hind, int laoKogus,
            string bränd, string materjal)
            : base(nimi, hind, laoKogus)
        {
            Bränd = bränd;
            Materjal = materjal;
        }

        public override string Kirjelda()
        {
            return $"Instrument: {Nimi}, Bränd: {Bränd}, Materjal: {Materjal}";
        }
    }
}