using MuusikaPood;
using MuusikaPood.MusicShop;
using System;
using System.Collections.Generic;

namespace MuusikaPood
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Toode> ostukorv = new List<Toode>();

            ostukorv.Add(new Instrument("Kitarr", 1200, 2, "Gibson", "Puit"));
            ostukorv.Add(new Noodid("Noodid", 25, 10, "Mozart", "Keskmine"));
            ostukorv.Add(new Tarvik("Keeled", 15, 20, "Kitarr"));
            ostukorv.Add(new KomplektPakkumine("Komplekt", 500, 3, 10));
            ostukorv.Add(new DigitaalToode("Video", 40, "MP4"));

            foreach (var t in ostukorv)
            {
                Console.WriteLine(t.Kirjelda());
            }

            Console.Write("Sisesta kogus: ");
            int kogus;

            if (int.TryParse(Console.ReadLine(), out kogus))
            {
                ostukorv[0].Müü(kogus);
            }
            else
            {
                Console.WriteLine("Vale sisend");
            }
        }
    }
}