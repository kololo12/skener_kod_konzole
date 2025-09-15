using skener_kod_konzole.Programy;
using System;
using System.Xml.Serialization;

class Program
{
    static Ctenar Log_in(List<Ctenar> ctenari)
    {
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
        return null;
    }

    static string Menu_uzivatel(List<Ctenar> ctenari, string aktualuzivatel)
    {
        Console.Clear();
        Console.WriteLine("=== Systém pro výjpujčky knih-  Uživatel: " + aktualuzivatel + " ===");
        Console.WriteLine("1. Zadání výpůjčky");
        Console.WriteLine("2. Seznam půjčených knih");
        Console.WriteLine("3. Sing out");
        Console.WriteLine("4. Konec");
        Console.WriteLine("====================");
        Console.Write("Vyberte možnost (1-4): ");
        
        string input = Console.ReadLine();

        switch (input)
        {
            case "1":
                // Funkce pro zadání výpůjčky
                return aktualuzivatel;
            case "2":
                // Funkce pro seznam půjčených knih čtenáře
                return aktualuzivatel;
            case "3":
                var temp = aktualuzivatel;
                aktualuzivatel = Log_in(ctenari).Name;
                if (aktualuzivatel == null)
                {
                    aktualuzivatel = temp;
                }
                return aktualuzivatel; ;
            case "4":
                return null;
            default:
                Console.WriteLine("Neplatná volba, zvolte číslo od 1 do 4.");
                return aktualuzivatel;
        }

    }

    static string Menu_ADMIN(List<Ctenar> ctenari, string aktualuzivatel)
    {
        // Vytiskneme hlavní menu
        Console.Clear();
        Console.WriteLine("=== Systém pro správu knihovny -  Uživatel: " + aktualuzivatel + " ===");
        Console.WriteLine("1. Tisk souhrnného přehledu");
        Console.WriteLine("2. Vyhledat čtenáře s překročením výpůjční doby");
        Console.WriteLine("3. Sing out");
        Console.WriteLine("4. Konec");
        Console.WriteLine("====================");
        Console.Write("Vyberte možnost (1-6): ");

        string input = Console.ReadLine();

        switch (input)
        {           
            case "1":
                // Funkce pro tisk souhrnného přehledu
                return aktualuzivatel;
            case "2":
                // Funkce pro vyhledání čtenářů s překročením výpůjční doby
                return aktualuzivatel;
            case "3":
                var temp = aktualuzivatel;
                aktualuzivatel = Log_in(ctenari).Name;
                if (aktualuzivatel == null)
                {
                    aktualuzivatel = temp;
                }
                return aktualuzivatel;
            case "4":
                return null;
            default:
                Console.WriteLine("Neplatná volba, zvolte číslo od 1 do 5.");
                return aktualuzivatel;
        }

    }



    static void Main()
    {
        List<Ctenar> ctenari = Ctenar.Nacist_Ctenare("../../../Data/ctenary.txt"); //nacteni ctenaru z Dat
        string aktualuzivatel = null;
        string isRunning = null;

        while (aktualuzivatel == null)
        {
            aktualuzivatel = Log_in(ctenari).Name;
            if (aktualuzivatel != null)
            {
                isRunning = "run";
            }   
        }

        

        while (isRunning != null)
        {
            if (aktualuzivatel == "ADMIN") isRunning = Menu_ADMIN(ctenari, aktualuzivatel);
            else isRunning = Menu_uzivatel(ctenari, aktualuzivatel);
            aktualuzivatel = isRunning;
        }

        Console.WriteLine("Děkujeme za použití programu!");
    }


}
