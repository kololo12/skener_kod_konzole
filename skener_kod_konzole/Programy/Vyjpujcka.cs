using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace skener_kod_konzole.Programy
{
    /// <summary>
    /// class která obsluhuje vyjpujcky
    /// </summary>
    public class Vyjpujcka
    {
        public int BookID { get; set; }
        public string ReaderID { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime ReturnDate { get; set; }

        // Konstruktor
        public Vyjpujcka(int bookID, string readerID, DateTime loanDate, DateTime returnDate)
        {
            BookID = bookID;
            ReaderID = readerID;
            LoanDate = loanDate;
            ReturnDate = returnDate;
        }

        //načtení z CSV souboru
        public static List<Vyjpujcka> Nacist_Vypujcky(string filePath)
        {
            var vypujcky = new List<Vyjpujcka>();

            foreach (var line in File.ReadAllLines(filePath))
            {
                if (!line.StartsWith("BookID")) // přeskočí hlavičku 
                {
                    var casti = line.Split(','); // rozdělí celý text na segmenty

                    Console.WriteLine(casti[0]);
                    int bookID = int.Parse(casti[0].Trim());  
                    string readerID = casti[1].Trim();
                    DateTime loanDate = DateTime.Parse(casti[2].Trim());
                    DateTime returnDate = DateTime.Parse(casti[3].Trim());

                    vypujcky.Add(new Vyjpujcka(bookID, readerID, loanDate, returnDate));
                }
            }

            return vypujcky;
        }

        //uložení do CSV souboru
        public static void Ulozit_Vypujcky(string filePath, List<Vyjpujcka> vypujcky)
        {
            List<string> lines = new List<string>();

            lines.Add("BookID,ReaderID,LoanDate,ReturnDate");

            foreach (var vyjpujcka in vypujcky)
            {
                lines.Add(vyjpujcka.BookID + "," +vyjpujcka.ReaderID + "," + vyjpujcka.LoanDate.ToString("yyyy-MM-dd") + "," + vyjpujcka.ReturnDate.ToString("yyyy-MM-dd"));
            }

            File.WriteAllLines(filePath, lines);
        }
    }

}
