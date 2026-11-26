using AutoszervizKezelo;
List<Munkalap> munkalapok = new List<Munkalap>();
string[] sorok = File.ReadAllLines("munkalapok.txt").Skip(1).ToArray();
Console.WriteLine("Rögzített munkalapok:");
foreach (string sor in sorok)
{
    Munkalap munkalap = new Munkalap(sor);
    munkalapok.Add(munkalap);
    Console.WriteLine(munkalap.ToString());
}
var legtobbetFizeto = munkalapok.Max(x => x.FizetendoOsszeg());
Console.WriteLine("\nAlapvető statisztikák:");
Console.WriteLine($"Szerviz teljes bevétele: {munkalapok.Sum(x => x.FizetendoOsszeg())} Ft");
Console.WriteLine($"Legrövidebb javítás: {munkalapok.Min(x => x.Munkaora)} óra, leghosszabb javítás: {munkalapok.Max(x => x.Munkaora)} óra");
Console.WriteLine($"Átlagos munkaidő: {munkalapok.Average(x => x.Munkaora):F0} óra");
Console.WriteLine($"Legtöbbet fizető ügyfél: {munkalapok.First(x => x.FizetendoOsszeg() == legtobbetFizeto).UgyfelNev} ({legtobbetFizeto} Ft)");
Console.WriteLine($"Fizetős munkalapok száma: {munkalapok.Count(x => x.FizetendoOsszeg() > 0)} db");
Console.WriteLine("\nMOTOR kategóriájú munkalapok:");
var motorMunkalapok = munkalapok.Where(x => x.Kategoria == "MOTOR");
foreach (var munkalapmotor in motorMunkalapok)
{
    Console.WriteLine($"{munkalapmotor.UgyfelNev} ({munkalapmotor.Munkaora} óra)");
}
Console.WriteLine("\nDöntések:");
bool volt = false;
foreach (var jelen in munkalapok)
{
    if (jelen.FizetendoOsszeg() > 150000)
    {
        volt = true;
    }
}
Console.WriteLine($"Volt 150 000 Ft feletti javítás: {(volt ? "Igen" : "Nem")}");
bool mindenAlkatresz = true;
foreach (var jelen in munkalapok)
{
    if (jelen.AlkatreszAr < 10000)
    {
        mindenAlkatresz = false;
    }
}
Console.WriteLine($"Minden munkalapon legalább 10 000 Ft az alkatrészár: {(mindenAlkatresz ? "Igen" : "Nem")}");
Console.WriteLine("\nTop 3 legmagasabb végösszegű munkalap:");
var legnagyobb = munkalapok.OrderByDescending(x => x.FizetendoOsszeg()).Take(3);
int sorszam = 1;
foreach (var jelen in legnagyobb)
{
    Console.WriteLine($"{sorszam}. {jelen.UgyfelNev} - {jelen.FizetendoOsszeg()} Ft");
    sorszam+=1;
}