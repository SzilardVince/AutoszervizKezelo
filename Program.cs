using AutoszervizKezelo;
List<Munkalap> munkalapok = new List<Munkalap>();
string[] sorok = File.ReadAllLines("munkalapok.txt").Skip(1).ToArray();
foreach (string sor in sorok)
{
    Munkalap munkalap = new Munkalap(sor);
    munkalapok.Add(munkalap);
    Console.WriteLine(munkalap.ToString());
}