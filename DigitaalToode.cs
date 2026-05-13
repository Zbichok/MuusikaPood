using System;
using System.Collections.Generic;
using System.Text;

namespace MuusikaPood
{
    class DigitaalToode : Toode
    {
        public string FailiTüüp { get; set; }

        public DigitaalToode(string nimi, double hind, string failiTüüp)
            : base(nimi, hind, int.MaxValue)
        {
            FailiTüüp = failiTüüp;
        }

        public override string Kirjelda()
        {
            return $"Digitaalne toode: {Nimi}, Fail: {FailiTüüp}";
        }

        public override bool OnLaos(int kogus)
        {
            return true;
        }

        public override void Müü(int kogus)
        {
            Console.WriteLine($"Fail \"{Nimi}\" saadetud kliendile.");
        }
    }
}
