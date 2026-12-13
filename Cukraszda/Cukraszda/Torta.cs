using System;
namespace Cukraszda {
    class Torta : Sutemeny {
        private int szelet;
        public int Szelet {
            get => szelet;
            set {
                if (value <= 0)
                {
                    throw new Exception($"A szeletek számának 0-nál nagyobbnak kell lennie: {value}");
                }
                szelet = value;
            }
        }
        public Torta(string tipus, string nev, int alapAr, int kaloria, bool glutenmentes, int cukorGramm, int keszitesiIdoPerc, int szelet): base(tipus, nev, alapAr, kaloria, glutenmentes, cukorGramm, keszitesiIdoPerc) {
            Szelet = szelet;
        }
        public override void Keszit() {
            Console.WriteLine($"{Nev}: piskóta sütése, krém készítése, rétegezés ({KeszitesiIdoPerc} perc).");
        }
        public override void Diszit() {
            Console.WriteLine($"{Nev}: bevonás, csokoládé díszítés.");
        }
        public override bool MinosegEllenorzes() {
            if (Szelet >= 8 && Kaloria / Szelet <= 450) {
                return true;
            }
            return false;
        }
    }
}