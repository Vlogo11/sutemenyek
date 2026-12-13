using System;
namespace Cukraszda {
    abstract class Sutemeny {
        private string tipus;
        private string nev;
        private int alapAr;
        private int kaloria;
        private bool glutenmentes;
        private int cukorGramm;
        private int keszitesiIdoPerc;
        private bool eladhato;
        public string Tipus {
            get => tipus;
            set {
                if (value == "Keksz" || value == "Torta" || value == "Muffin") {
                    tipus = value;
                }
                else {
                    throw new Exception($"Ismeretlen típus: {value}");
                }
            }
        }
        public string Nev {
            get => nev;
            set {
                if (string.IsNullOrWhiteSpace(value)) {
                    throw new Exception("A név nem lehet üres!");
                }
                nev = value;
            }
        }
        public int AlapAr {
            get => alapAr;
            set {
                if (value < 0) {
                    throw new Exception($"Az ár nem lehet negatív: {value}");
                }
                alapAr = value;
            }
        }
        public int Kaloria {
            get => kaloria;
            set {
                if (value < 0) {
                    throw new Exception($"A kalória nem lehet negatív: {value}");
                }
                kaloria = value;
            }
        }
        public bool Glutenmentes {
            get => glutenmentes;
            set => glutenmentes = value;
        }
        public int CukorGramm {
            get => cukorGramm;
            set {
                if (value < 0) {
                    throw new Exception($"A cukor mennyisége nem lehet negatív: {value}");
                }
                cukorGramm = value;
            }
        }
        public int KeszitesiIdoPerc {
            get => keszitesiIdoPerc;
            set {
                if (value <= 0) {
                    throw new Exception($"A készítési időnek 0-nál nagyobbnak kell lennie: {value}");
                }
                keszitesiIdoPerc = value;
            }
        }
        public bool Eladhato {
            get => eladhato;
            set => eladhato = value;
        }
        public Sutemeny(string tipus, string nev, int alapAr, int kaloria, bool glutenmentes, int cukorGramm, int keszitesiIdoPerc) {
            Tipus = tipus;
            Nev = nev;
            AlapAr = alapAr;
            Kaloria = kaloria;
            Glutenmentes = glutenmentes;
            CukorGramm = cukorGramm;
            KeszitesiIdoPerc = keszitesiIdoPerc;
            Eladhato = true;
        }
        public void Info() {
            string gluten = "glutént tartalmaz";
            if (Glutenmentes) {
                gluten = "gluténmentes";
            }
            string eladhatoSzoveg = "NEM eladható";
            if (Eladhato) {
                eladhatoSzoveg = "eladható";
            }
            Console.WriteLine($"{Tipus}: {Nev}, {AlapAr} Ft, {Kaloria} kcal, {CukorGramm} g cukor, {KeszitesiIdoPerc} perc, {gluten}, {eladhatoSzoveg}");
        }

        public void Akcio(int szazalek) {
            if (szazalek > 0 && szazalek < 100) {
                AlapAr = AlapAr * (100 - szazalek) / 100;
            }
            else {
                Console.WriteLine($"Hibás százalék: {szazalek}");
            }
        }
        public void CukorCsokkentes(int gramm) {
            if (gramm <= 0) {
                Console.WriteLine($"  Hibás érték: {gramm} g");
                return;
            }
            if (gramm > CukorGramm) {
                gramm = CukorGramm;
            }
            CukorGramm = CukorGramm - gramm;
            int ujKaloria = Kaloria - gramm * 4;
            if (ujKaloria < 0) {
                ujKaloria = 0;
            }
            Kaloria = ujKaloria;
        }
        public void TiltEladas() {
            Eladhato = false;
        }
        public abstract void Keszit();
        public abstract void Diszit();
        public abstract bool MinosegEllenorzes();
    }
}