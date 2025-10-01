using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace skener_kod_konzole.Programy
{
    /// <summary>
    /// classa která obsluhuje ctenáře
    /// </summary>
    public class Ctenar
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public List<Vyjpujcka> Pujceneknihy { get; set; }

        //konstruktor
        public Ctenar(string id, string name)
        {
            ID = id;
            Name = name;
            Pujceneknihy = new List<Vyjpujcka>();
        }

        //načtení z CSV souboru
        public static List<Ctenar> Nacist_Ctenare(string filePath)
        {
            var ctenari = new List<Ctenar>();

            foreach (var line in File.ReadAllLines(filePath))
            {
                if (!line.StartsWith("ID")) //přeskočit hlavičku CSV souboru
                {
                    var casti = line.Split(',');   // rozdělím string tam kde je ,

                    string id = casti[0].Trim();   // ID
                    string name = casti[1].Trim(); // Name

                    ctenari.Add(new Ctenar(id, name)); // vytvořim si (vlastně spíše vytáhnu z "databáze") Ctenáře a přidám ho do listu
                }; 

               
            }

            return ctenari;
        }

    }

}
