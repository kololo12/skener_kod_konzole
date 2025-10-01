using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace skener_kod_konzole.Programy
{
    /// <summary>
    /// classa která obsluhuje práci s knihami
    /// </summary>
    public class Kniha
    {
        public int ID { get; set; }
        public string Title { get; set; }
        public int Count { get; set; }
        public bool IsAvailable { get; set; }
        public int Days { get; set; }

        // Konstruktor
        public Kniha(int id, string title,int count, bool isAvailable,int days)
        {
            ID = id;
            Title = title;
            Count = count;
            IsAvailable = isAvailable;
            Days = days;
        }

        //načtení z CSV souboru
        public static List<Kniha> Nacist_Knihy(string filePath)
        {
            var knihy = new List<Kniha>();

            foreach (var line in File.ReadAllLines(filePath))
            {
                if (!line.StartsWith("ID")) // přeskočit hlavičku CSV souboru
                {
                    var casti = line.Split(',');

                    int id = int.Parse(casti[0].Trim());         
                    string title = casti[1].Trim();      
                    int count = int.Parse(casti[2].Trim());
                    bool isAvailable = bool.Parse(casti[3].Trim());
                    int days = int.Parse(casti[2].Trim());

                    knihy.Add(new Kniha(id, title,count, isAvailable, days));
                }
            }

            return knihy;
        }

        //uložení do CSV souboru
        public static void Ulozit_Knihy(string filePath, List<Kniha> knihy)
        {
            List<string> lines = new List<string>();

            // Přidáme hlavičku
            lines.Add("ID,Title,Count,IsAvailable");

            foreach (var k in knihy)
            {
                lines.Add(k.ID + "," + k.Title + "," + k.Count + "," + k.IsAvailable);
            }

            File.WriteAllLines(filePath, lines);
        }
    }

}
