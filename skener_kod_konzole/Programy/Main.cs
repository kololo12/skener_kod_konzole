using skener_kod_konzole.Programy;
using System;
using System.Xml.Serialization;

class Program
{
    //login pro ctenare pokud se nepovede vraci null
    static Ctenar Log_in(List<Ctenar> ctenari)
    {
        Console.Clear();
        Console.WriteLine("naskenujte uživatelskou kartu");
        string vlezokod = Console.ReadLine();

        //projde list ctenaru a porovná když existuje tak se vrátí jeho objekt
        foreach (Ctenar ctenar in ctenari) 
        {
            if (ctenar.ID == vlezokod)
            {
                Console.WriteLine("uspešný log-in");
                return ctenar;
            }
        }
        Console.WriteLine("neuspešný log-in");
        Console.ReadKey();
        return null;
    }

    //zadání výjpujčky
    static void Zadaní_vyjpujcka(List<Ctenar> ctenari)
    {
        List<Kniha> knihy = Kniha.Nacist_Knihy("../../../Data/knihy.txt"); //nacteni knih z Dat
        List<Vyjpujcka> vyjpujcky = Vyjpujcka.Nacist_Vypujcky("../../../Data/pujcky.txt"); //nacteni knih z Dat

        Console.Clear();
        Console.WriteLine("=== Zadání výpůjčky ===");

        // Přihlášení
        Console.WriteLine("zadejte Ctenare");
        Ctenar prihlaseny = Log_in(ctenari);
        if (prihlaseny == null)
        {
            Console.WriteLine("Přihlášení se nezdařilo.");
            Console.ReadKey();
            return;
        }

        Console.Write("Zadejte číslo knihy, kterou si chcete vypůjčit: ");
        int IDknihy_uzivatel = int.Parse(Console.ReadLine());

        //projede každou knihy v seznamu 
        foreach(Kniha kniha in knihy)
        {
            if(kniha.ID == IDknihy_uzivatel) //najde knihu v seznamu knih
            {
                if(kniha.Count != 0) //zkontroluje jestli je dostupná
                {
                    var nova_vyjpujcka = new Vyjpujcka(kniha.ID, prihlaseny.ID, DateTime.Now, DateTime.Today); //přidání výjpujčky do seznamu (nastaví pujcení i vracení na stejný cas aby bylo poznat že je kniha pujčená)
                    vyjpujcky.Add(nova_vyjpujcka);
                    kniha.Count--; 
                    if (kniha.Count == 0) kniha.IsAvailable = false;

                    Kniha.Ulozit_Knihy("../../../Data/knihy.txt", knihy);  //uložení do cvs "databáze"
                    Vyjpujcka.Ulozit_Vypujcky("../../../Data/pujcky.txt", vyjpujcky);   //uložení do cvs "databáze"

                    Vyjpujcka.Ulozit_Vypujcky("../../../reporty/historie.txt", vyjpujcky);

                    Console.WriteLine("kniha: " + kniha.Title + "byla pujčena:" + prihlaseny.Name);
                    Console.ReadKey();
                    return;
                }
                else
                {
                    Console.WriteLine("kniha není dostupná");
                    Console.ReadKey();
                    return;
                }
            }            
        }
        Console.WriteLine("kniha neexistuje");
        Console.ReadKey();      
    }

    //vyhledá seznam pujcených knih podle readerID
    public static List<Vyjpujcka> SeznamPujcenychKnih(List<Vyjpujcka> vypujcky, string readerID)
    {
        var seznam = new List<Vyjpujcka>();

        foreach (var v in vypujcky)
        {
            if (v.ReaderID == readerID && v.LoanDate == v.ReturnDate)
            {
                seznam.Add(v);
            }
        }

        return seznam;
    }

    //vyhledá seznam lidí co jsi pujcili knihu
    static List<Ctenar> SeznamLidiCoSiPucilyPodleKnihy(List<Vyjpujcka> vypujcky, List<Ctenar> ctenari, int bookID)
    {
        var seznam = new List<Ctenar>();
        var readerIDs = new List<string>();

        foreach (var v in vypujcky)
        {
            if (v.BookID == bookID && v.LoanDate == v.ReturnDate) //zkontroluje jestli je kniha hledaná a zároveň jestli není už vrácená
            {
                if (!readerIDs.Contains(v.ReaderID))
                {
                    readerIDs.Add(v.ReaderID);
                }
            }
        }

        foreach (var ctenar in ctenari) //přidání do seznamu
        {
            if (readerIDs.Contains(ctenar.ID))
            {
                seznam.Add(ctenar);
            }
        }

        return seznam;
    }
    
    //najde název knihy podle ID knihy
    static string NajdiNazevKnihyPodleID(List<Kniha> knihy, int bookID)
    {
        foreach (var kniha in knihy)
        {
            if (kniha.ID == bookID)
            {
                return kniha.Title;
            }
        }
        return "";
    }

    //hlavní menu ke kterému se vrátím pokaždé co něco provedu
    static bool Menu_uzivatel(List<Ctenar> ctenari)
    {
        //GUI menu
        Console.Clear();
        Console.WriteLine("=== Systém pro výjpujčky knih ===");
        Console.WriteLine("1. Zadání výpůjčky");
        Console.WriteLine("2. Seznam půjčených knih podle čtenar");
        Console.WriteLine("3. Seznam půjčení podle knih");
        Console.WriteLine("4. Překročení povolené výpůjční doby");
        Console.WriteLine("5. Vraceni knihy");
        Console.WriteLine("6. Konec");
        Console.WriteLine("====================");
        Console.Write("Vyberte možnost (1-6): ");
        
        string input = Console.ReadLine();

        //logika menu
        switch (input)
        {
            case "1": //zadání výpůjčky
                Zadaní_vyjpujcka(ctenari);
                return true;
            case "2": //seznam půjčených knih podle čtenar
                Console.Clear();
                List<Vyjpujcka> vyjpujcky = Vyjpujcka.Nacist_Vypujcky("../../../Data/pujcky.txt");
                var ctenar = Log_in(ctenari);
                if (ctenar == null) return true;
                List<Vyjpujcka> pujceneKnihy = SeznamPujcenychKnih(vyjpujcky, ctenar.ID);
                Console.Clear();
                List<Kniha> knihy = Kniha.Nacist_Knihy("../../../Data/knihy.txt"); 

                Console.WriteLine("Seznam půjčených knih:");
                File.WriteAllText("../../../reporty/pujcene_knihy_report.txt", "ctenar: " + ctenar.Name + "\n");
                foreach (var v in pujceneKnihy)
                {
                    string temp = $"Kniha: {NajdiNazevKnihyPodleID(knihy, v.BookID)} ID: {v.BookID}, Datum výpůjčky: {v.LoanDate:yyyy-MM-dd}";
                    Console.WriteLine(temp);
                    File.AppendAllText("../../../reporty/pujcene_knihy_report.txt", temp + "\n");
                }
                Console.WriteLine("seznam je na: skener_kod_konzole/skener_kod_konzole.csproj/reporty/pujcene_knihy_report.txt");
                Console.WriteLine("----------------------------------------------------------------------");
                Console.ReadKey();

                return true;
            case "3": //seznam půjčení podle knih
                Console.Clear();
                List<Vyjpujcka> vyjpujcky_2 = Vyjpujcka.Nacist_Vypujcky("../../../Data/pujcky.txt");
                Console.Clear();
                Console.WriteLine("Zadejte ID Knihy: ");

                int bookID = int.Parse(Console.ReadLine());
                SeznamLidiCoSiPucilyPodleKnihy(vyjpujcky_2, ctenari, bookID);

                Console.WriteLine("Seznam čtenářů, kteří si půjčili knihu:");
                File.WriteAllText("../../../reporty/lidicosipucili.txt", "kniha: " + bookID + "\n");
                foreach (var ctenarek in SeznamLidiCoSiPucilyPodleKnihy(vyjpujcky_2, ctenari, bookID))
                {
                    string temp = $"Čtenář: {ctenarek.Name} (ID: {ctenarek.ID})";
                    Console.WriteLine(temp);
                    File.AppendAllText("../../../reporty/lidicosipucili.txt", temp + "\n");
                }
                Console.WriteLine("seznam je na: skener_kod_konzole/skener_kod_konzole.csproj/reporty/lidicosipucili.txt");
                Console.ReadKey();

                return true;
            case "4": //překročení povolené výpůjční doby
                Console.Clear();
                List<Vyjpujcka> vyjpujcky_3 = Vyjpujcka.Nacist_Vypujcky("../../../Data/pujcky.txt");
                List<Kniha> knihy_dlouho = Kniha.Nacist_Knihy("../../../Data/knihy.txt");
                Console.Clear();

                Console.WriteLine("Seznam čtenářů, kteří překročili povolenou výpůjční dobu:");
                File.WriteAllText("../../../reporty/nevracene_knihy_report.txt", "");
                foreach (var v in vyjpujcky_3)
                {
                    if ((DateTime.Today - v.LoanDate).TotalDays > 30 && v.LoanDate == v.ReturnDate)
                    {
                        Ctenar ctenarek = null;
                        foreach (var c in ctenari)
                        {
                            if (c.ID == v.ReaderID)
                            {
                                ctenarek = c;
                                break;
                            }
                        }

                        if (ctenarek != null)
                        {
                            string temp = $"Čtenář: {ctenarek.Name} (ID: {ctenarek.ID}), Kniha ID: {v.BookID}, Datum výpůjčky: {v.LoanDate:yyyy-MM-dd}";
                            Console.WriteLine(temp);
                            File.AppendAllText("../../../reporty/nevracene_knihy_report.txt", temp + "\n");
                            Console.ReadKey();                    
                        }
                    }
                }
                Console.WriteLine("Žádní jiný čtenáři nepřekročili povolenou výpůjční dobu.");
                Console.WriteLine("seznam je na: skener_kod_konzole/skener_kod_konzole.csproj/reporty/nevracene_knihy_report.txt");
                Console.ReadKey();
                return true;
            case "5": //vraceni knihy
                Console.Clear();
                List<Vyjpujcka> vyjpujcky_vraceni = Vyjpujcka.Nacist_Vypujcky("../../../Data/pujcky.txt");
                List<Kniha> knihy_vraceni = Kniha.Nacist_Knihy("../../../Data/knihy.txt");
                var ctenar_vraceni = Log_in(ctenari);
                if (ctenar_vraceni == null) return true;
 
                var nevracene = SeznamPujcenychKnih(vyjpujcky_vraceni, ctenar_vraceni.ID);
                if (nevracene.Count == 0)
                {
                    Console.WriteLine("Nemáte žádné půjčené knihy.");
                    Console.ReadKey();
                    return true;
                }

                Console.WriteLine("Vaše půjčené knihy:");
                for (int i = 0; i < nevracene.Count; i++)
                {
                    string temp = $"{i + 1}. Kniha ID: {nevracene[i].BookID}, Datum výpůjčky: {nevracene[i].LoanDate:yyyy-MM-dd}";
                    Console.WriteLine(temp); 
                }
                Console.Write("Zadejte číslo knihy, kterou chcete vrátit: ");
                int bookID_2 = int.Parse(Console.ReadLine());

                foreach (var vyjpujcka in nevracene)
                {
                    if (vyjpujcka.BookID == bookID_2 && vyjpujcka.ReaderID == ctenar_vraceni.ID)
                    {                     
                        vyjpujcka.ReturnDate = DateTime.Today.AddDays(1);

                        foreach (var kniha in knihy_vraceni)
                        {
                            if (kniha.ID == vyjpujcka.BookID)
                            {
                                kniha.Count++;
                                kniha.IsAvailable = true;
                            }
                        }

                        Vyjpujcka.Ulozit_Vypujcky("../../../Data/pujcky.txt", vyjpujcky_vraceni);
                        Kniha.Ulozit_Knihy("../../../Data/knihy.txt", knihy_vraceni);
                        Console.WriteLine("uspěšně jsi vrátil knihu");
                        Console.ReadKey();
                        return true;
                    }
                }

                Console.WriteLine("Kniha byla úspěšně vrácena.");
                Console.ReadKey();
                return true;
            case "6": //konec
                return false;
            default:
                Console.WriteLine("Neplatná volba, zvolte číslo od 1 do 6.");
                return true;
        }

    }


    static void Main()
    {
        List<Ctenar> ctenari = Ctenar.Nacist_Ctenare("../../../Data/ctenary.txt"); //nacteni ctenaru z Dat

        bool isRunning = true;
        
        //zapnutí menu pokud menu vrátí false tak se program vypne
        while (isRunning == true)
        {
            isRunning = Menu_uzivatel(ctenari);
        }

        Console.WriteLine("Děkujeme za použití programu!");
    }


}
