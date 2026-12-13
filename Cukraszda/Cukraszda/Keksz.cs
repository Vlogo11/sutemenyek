using System;
namespace Cukraszda {
    class Keksz : Sutemeny {
        private int darabPerDoboz;
        public int DarabPerDoboz {
            get => darabPerDoboz;
            set {
                if (value <= 0) {
                    throw new Exception($"A darabszámnak 0-nál nagyobbnak kell lennie: {value}");
                }
                darabPerDoboz = value;
            }
        }

        public Keksz(string tipus, string nev, int alapAr, int kaloria, bool glutenmentes, int cukorGramm, int keszitesiIdoPerc, int darabPerDoboz): base(tipus, nev, alapAr, kaloria, glutenmentes, cukorGramm, keszitesiIdoPerc) {
            DarabPerDoboz = darabPerDoboz;
        }
        public override void Keszit() {
            Console.WriteLine($"{Nev}: tészta kinyújtása, kiszaggatás, sütés {KeszitesiIdoPerc} percig.");
        }
        public override void Diszit() {
            Console.WriteLine($"{Nev}: porcukorral megszórva.");
        }
        public override bool MinosegEllenorzes() {
            if (CukorGramm <= 30 && DarabPerDoboz >= 6) {
                return true;
            }
            return false;
        }
    }
}