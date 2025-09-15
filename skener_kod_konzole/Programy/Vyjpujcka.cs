using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace skener_kod_konzole.Programy
{
    public class Vyjpujcka
    {
        public string BookID { get; set; }
        public string ReaderID { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime DueDate { get; set; }

        // Konstruktor
        public Vyjpujcka(string bookID, string readerID, DateTime loanDate, DateTime dueDate)
        {
            BookID = bookID;
            ReaderID = readerID;
            LoanDate = loanDate;
            DueDate = dueDate;
        }
    }

}
