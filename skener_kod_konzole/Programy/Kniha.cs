using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace skener_kod_konzole.Programy
{
    public class Kniha
    {
        public int ID { get; set; }
        public string Title { get; set; }
        public int Count { get; set; }
        public bool IsAvailable { get; set; }

        // Konstruktor
        public Kniha(int id, string title,int count, bool isAvailable)
        {
            ID = id;
            Title = title;
            Count = count;
            IsAvailable = isAvailable;
        }

        public static List<Kniha> Nacist_Knihy(string filePath)
        {
            var knihy = new List<Kniha>();

            foreach (var line in File.ReadAllLines(filePath))
            {
                if (!line.StartsWith("ID")) // přeskočit hlavičku CSV souboru
                {
                    var casti = line.Split(',');

                    int id = int.Parse(casti[0].Trim());         // ID
                    string title = casti[1].Trim();      // Title
                    int count = int.Parse(casti[2].Trim());
                    bool isAvailable = bool.Parse(casti[3].Trim()); // IsAvailable
                    

                    knihy.Add(new Kniha(id, title,count, isAvailable));
                }
            }

            return knihy;
        }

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
