using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace skener_kod_konzole.Programy
{
    public class Kniha
    {
        public string ID { get; set; }
        public string Title { get; set; }
        public bool IsAvailable { get; set; }

        // Konstruktor
        public Kniha(string id, string title, bool isAvailable)
        {
            ID = id;
            Title = title;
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

                    string id = casti[0].Trim();         // ID
                    string title = casti[1].Trim();      // Title
                    bool isAvailable = bool.Parse(casti[3].Trim()); // IsAvailable

                    knihy.Add(new Kniha(id, title, isAvailable));
                }
            }

            return knihy;
        }
    }

}
