using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace AutoszervizKezelo
{
    public class Munkalap
    {
        public string UgyfelNev { get; set; }
        public string Kategoria { get; set; }
        public int Munkaora { get; set; }
        public int AlkatreszAr { get; set; }
        public bool Garancialis { get; set; }
        public Munkalap(string sor)
        {
            string[] adat = sor.Split(';');
            UgyfelNev = adat[0];
            Kategoria = adat[1];
            Munkaora = int.Parse(adat[2]);
            AlkatreszAr = int.Parse(adat[3]);
            Garancialis = bool.Parse(adat[4]);
        }
        public int FizetendoOsszeg()
        {
            int osszeg = 0;
            if (Garancialis)
            {
                osszeg = 0;
            }
            else
            {
                if (Kategoria == "MOTOR")
                {
                    osszeg += 15000;
                }
                else
                {
                    osszeg += AlkatreszAr+(12000*Munkaora);
                }
                

            }
            return osszeg;
       
        }
        override public string ToString()
        {
            return $"{UgyfelNev} ({Kategoria}): {Munkaora} óra, alkatrész: {AlkatreszAr} Ft [{(Garancialis ? "Garanciális" : "Nem garanciális")}] - Fizetendő: {FizetendoOsszeg()} Ft";
        }
    }
}
