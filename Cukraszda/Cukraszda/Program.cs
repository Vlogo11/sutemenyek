using System;
using System.Collections.Generic;
using System.Text;
namespace Cukraszda {
    class Program {
        static void Main(string[] args) {
            Console.OutputEncoding = Encoding.UTF8;
            List<Sutemeny> sutemenyek;
            try {
                sutemenyek = new List<Sutemeny>()
                {
                    new Keksz("Keksz", "Vajas keksz", 1200, 480, false, 22, 25, 12),
                    new Keksz("Keksz", "Zabpelyhes keksz", 1500, 420, true, 18, 30, 10),
                    new Keksz("Keksz", "Csokis keksz", 1400, 520, false, 34, 25, 8),
                    new Torta("Torta", "Dobostorta", 12000, 3600, false, 280, 180, 12),
                    new Torta("Torta", "Sacher-torta", 11000, 4200, false, 320, 150, 8),
                    new Torta("Torta", "Répatorta", 9500, 2800, true, 210, 120, 10),
                    new Muffin("Muffin", "Áfonyás muffin", 650, 350, false, 28, 35, "áfonya"),
                    new Muffin("Muffin", "Csokis muffin", 700, 430, false, 38, 35, "csokikrém"),
                    new Muffin("Muffin", "Banános muffin", 600, 310, true, 22, 30, "nincs"),
                    new Muffin("Muffin", "Málnás muffin", 680, 360, true, 26, 35, "málna")
                };
            }
            catch (Exception hiba) {
                Console.WriteLine($"Hibás adat a sütemények között: {hiba.Message}");
                Console.ReadKey();
                return;
            }
            Console.WriteLine($"A cukrászdában {sutemenyek.Count} féle sütemény van.");

            Console.WriteLine();
            Console.WriteLine("Elkészítés és minőségellenőrzés");
            for (int i = 0; i < sutemenyek.Count; i++) {
                sutemenyek[i].Keszit();
                sutemenyek[i].Diszit();
                if (sutemenyek[i].MinosegEllenorzes() == false) {
                    sutemenyek[i].TiltEladas();
                    Console.WriteLine($"  -> {sutemenyek[i].Nev} nem felelt meg, nem adható el!");
                }
            }
            Console.WriteLine();
            Console.WriteLine("A sütemények adatai");
            for (int i = 0; i < sutemenyek.Count; i++) {
                sutemenyek[i].Info();
            }
            int osszKaloria = 0;
            for (int i = 0; i < sutemenyek.Count; i++) {
                osszKaloria = osszKaloria + sutemenyek[i].Kaloria;
            }
            double atlag = (double)osszKaloria / sutemenyek.Count;
            Console.WriteLine();
            Console.WriteLine($"Átlagos kalóriatartalom: {Math.Round(atlag, 1)} kcal");
            int maxIndex = 0;
            for (int i = 1; i < sutemenyek.Count; i++) {
                if (sutemenyek[i].AlapAr > sutemenyek[maxIndex].AlapAr) {
                    maxIndex = i;
                }
            }
            Console.WriteLine($"A legdrágább: {sutemenyek[maxIndex].Nev} ({sutemenyek[maxIndex].AlapAr} Ft)");
            int j = 0;
            while (j < sutemenyek.Count && !(sutemenyek[j].Tipus == "Torta" && sutemenyek[j].Glutenmentes)) {
                j++;
            }
            Console.WriteLine();
            if (j < sutemenyek.Count) {
                Console.WriteLine($"Van gluténmentes torta: {sutemenyek[j].Nev}");
            }
            else {
                Console.WriteLine("Nincs gluténmentes torta.");
            }
            Console.WriteLine();
            Console.WriteLine("Gluténmentes és eladható sütemények:");
            for (int i = 0; i < sutemenyek.Count; i++) {
                if (sutemenyek[i].Glutenmentes && sutemenyek[i].Eladhato) {
                    Console.WriteLine($"  - {sutemenyek[i].Nev}");
                }
            }
            int kekszDb = 0;
            int tortaDb = 0;
            int muffinDb = 0;
            for (int i = 0; i < sutemenyek.Count; i++) {
                if (sutemenyek[i].Tipus == "Keksz") {
                    kekszDb++;
                }
                else if (sutemenyek[i].Tipus == "Torta") {
                    tortaDb++;
                }
                else {
                    muffinDb++;
                }
            }
            Console.WriteLine($"\nKeksz: {kekszDb} db\nTorta: {tortaDb} db\nMuffin: {muffinDb} db");
            Console.WriteLine();
            Console.WriteLine("Torta akció");
            int szazalek = 0;
            bool jo = false;
            while (!jo) {
                Console.Write("Hány százalék kedvezmény legyen (1-99)? ");
                try {
                    szazalek = int.Parse(Console.ReadLine());
                    if (szazalek >= 1 && szazalek <= 99) {
                        jo = true;
                    }
                    else {
                        Console.WriteLine("A számnak 1 és 99 között kell lennie!");
                    }
                }
                catch (FormatException) {
                    Console.WriteLine("Ez nem szám, próbáld újra!");
                }
                catch (ArgumentNullException) {
                    Console.WriteLine("Nincs bemenet, 10% kedvezményt adok.");
                    szazalek = 10;
                    jo = true;
                }
            }
            for (int i = 0; i < sutemenyek.Count; i++) {
                if (sutemenyek[i].Tipus == "Torta") {
                    int regiAr = sutemenyek[i].AlapAr;
                    sutemenyek[i].Akcio(szazalek);
                    Console.WriteLine($"  {sutemenyek[i].Nev}: {regiAr} Ft -> {sutemenyek[i].AlapAr} Ft");
                }
            }
            Console.WriteLine();
            Console.WriteLine("A muffinok cukrának csökkentése 10 grammal");
            for (int i = 0; i < sutemenyek.Count; i++) {
                if (sutemenyek[i].Tipus == "Muffin") {
                    sutemenyek[i].CukorCsokkentes(10);
                    Console.WriteLine($"  {sutemenyek[i].Nev}: {sutemenyek[i].CukorGramm} g cukor, {sutemenyek[i].Kaloria} kcal");
                }
            }
            int minIndex = -1;
            for (int i = 0; i < sutemenyek.Count; i++) {
                if (sutemenyek[i].Eladhato)
                {
                    if (minIndex == -1 || sutemenyek[i].AlapAr < sutemenyek[minIndex].AlapAr)
                    {
                        minIndex = i;
                    }
                }
            }
            Console.WriteLine();
            if (minIndex == -1) {
                Console.WriteLine("Nincs eladható sütemény.");
            }
            else {
                Console.WriteLine($"A legolcsóbb eladható: {sutemenyek[minIndex].Nev} ({sutemenyek[minIndex].AlapAr} Ft)");
            }
        }
    }
}