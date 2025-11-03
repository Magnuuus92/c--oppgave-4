using System.Net.Http.Headers;
using System.Security.Cryptography.X509Certificates;
using System.Windows.Markup;
using DigiApp;
public static class Program
{
    public static void Main(string[] args)
    {
        var lines = File.ReadAllLines(@"C:\Users\MMSor\Desktop\kodemappe-prosjekter\c#\c# oppgave 4\dataset\archive\DigiDB_digimonlist.csv");
        var digimons = new List<Digimon>();

        for (int i = 1; i < lines.Length; i++)
        {
            var values = lines[i].Split(',');

            var digimon = new Digimon
            {
                Number = int.Parse(values[0]),
                DigimonName = values[1],
                Stage = values[2],
                Type = values[3],
                Attribute = values[4],
                Memory = int.Parse(values[5]),
                EquipSlots = int.Parse(values[6]),
                Lv50Hp = int.Parse(values[7]),
                Lv50Sp = int.Parse(values[8]),
                Lv50Atk = int.Parse(values[9]),
                Lv50Def = int.Parse(values[10]),
                Lv50Int = int.Parse(values[11]),
                Lv50Spd = int.Parse(values[12])

            };
            digimons.Add(digimon);


        }
        // i koden imellom forstår jeg ikke hvorfor den skriver ut digimon som ikke er champions
        var champions = digimons.Where(d => d.Stage == "Champion");
        foreach (var d in digimons)
        {
            Console.WriteLine(d.DigimonName + " - " + d.Stage);
        }
        // i koden imellom forstår jeg ikke hvorfor den skriver ut digimon som ikke er champions
        var digimonFiltered = digimons
        .Where(digimons => digimons.Type == "Virus")
        .Where(digimons => digimons.Attribute == "Neutral")
        .Select(digimons => new { DigimonName = digimons.DigimonName });

        foreach (var digiVirus in digimonFiltered)
        {
            Console.WriteLine($"Dette er en digimon som har neutral attribut og Virus type:{digiVirus.DigimonName}");
        }

    }





}