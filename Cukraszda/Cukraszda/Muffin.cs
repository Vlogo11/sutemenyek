using System;
namespace Cukraszda {
    class Muffin : Sutemeny {
        private string toltelek;
        public string Toltelek {
            get => toltelek;
            set {
                if (string.IsNullOrEmpty(value)) {
                    throw new Exception("A töltelék nem lehet üres (ha nincs, írd: nincs)!");
                }
                toltelek = value;
            }
        }
        public Muffin(string tipus, string nev, int alapAr, int kaloria, bool glutenmentes, int cukorGramm, int keszitesiIdoPerc, string toltelek) : base(tipus, nev, alapAr, kaloria, glutenmentes, cukorGramm, keszitesiIdoPerc) {
            Toltelek = toltelek;
        }
        public override void Keszit() {
            Console.WriteLine($"{Nev}: massza kikeverése, formába töltés, sütés {KeszitesiIdoPerc} percig.");
        }
        public override void Diszit() {
            if (Toltelek == "nincs") {
                Console.WriteLine($"{Nev}: tejszínhab a tetejére.");
            }
            else {
                Console.WriteLine($"{Nev}: {Toltelek} töltelékkel.");
            }
        }
        public override bool MinosegEllenorzes() {
            if (Kaloria <= 400 && CukorGramm <= 35) {
                return true;
            }
            return false;
        }
    }
}