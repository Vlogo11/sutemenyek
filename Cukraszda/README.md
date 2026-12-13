# Cukrászda és sütemények

C# konzolos alkalmazás, amely egy cukrászda süteményeit kezeli.
A program egy **absztrakt ősosztályra** (`Sutemeny`) és három belőle **leszármaztatott gyerekosztályra** (`Keksz`, `Torta`, `Muffin`) épül.
A süteményeket a program egy `List<Sutemeny>` listában hozza létre, feladatokat old meg velük (érettségi stílusban), és az eredményeket a konzolra írja ki.

---

## Tartalom

1. [A feladat](#1-a-feladat)
2. [A projekt felépítése](#2-a-projekt-felépítése)
3. [Futtatás](#3-futtatás)
4. [Az adatok létrehozása](#4-az-adatok-létrehozása)
5. [Alapfogalmak (OOP)](#5-alapfogalmak-oop)
6. [A `Sutemeny` ősosztály](#6-a-sutemeny-ősosztály)
7. [A gyerekosztályok](#7-a-gyerekosztályok)
8. [A főprogram feladatai](#8-a-főprogram-feladatai-programcs)
9. [Hibakezelés](#9-hibakezelés)
10. [Egyéb C# tudnivalók a kódból](#10-egyéb-c-tudnivalók-a-kódból)
11. [Példa kimenet](#11-példa-kimenet)

---

## 1. A feladat

**36. Cukrászda és sütemények (Sutemeny)**

| Elvárás | Megvalósítás |
|---|---|
| Közös adattagok | `Nev`, `AlapAr`, `Kaloria`, `Glutenmentes`, `CukorGramm`, `KeszitesiIdoPerc`, `Eladhato` |
| Kész (konkrét) metódusok | `Info()`, `Akcio(szazalek)`, `CukorCsokkentes(gramm)`, `TiltEladas()` |
| Absztrakt metódusok | `Keszit()`, `Diszit()`, `MinosegEllenorzes()` |
| Gyerekosztályok | `Keksz`, `Torta`, `Muffin` |

A feladat legalább 2 gyerekosztályt kért, a programban mind a 3 szerepel.

---

## 2. A projekt felépítése

```
Cukraszda/
├── Cukraszda.slnx            ← a Visual Studio megoldásfájl (ezt kell megnyitni)
├── README.md                 ← ez a leírás
└── Cukraszda/
    ├── Cukraszda.csproj      ← projektfájl (.NET Framework 4.7.2)
    ├── Program.cs            ← főprogram: a lista létrehozása, feladatok, kiírás
    ├── Sutemeny.cs           ← absztrakt ősosztály
    ├── Keksz.cs              ← gyerekosztály
    ├── Torta.cs              ← gyerekosztály
    └── Muffin.cs             ← gyerekosztály
```

Minden osztály külön fájlban van, ez átláthatóbb, és így szokás C#-ban.

---

## 3. Futtatás

1. Nyisd meg a `Cukraszda.slnx` fájlt Visual Studióban.
2. Nyomd meg az **F5**-öt (vagy a zöld ▶ Start gombot).
3. A 10. feladatnál a program bekér egy számot (a kedvezmény százalékát), írd be és nyomj Entert.
4. A végén egy gombnyomásra kilép.

---

## 4. Az adatok létrehozása

A süteményeket a `Program.cs` elején, közvetlenül a kódban hozzuk létre: egy `List<Sutemeny>` listát töltünk fel, és ezen belül minden elem egy konkrét gyerekosztályból készül a `new` kulcsszóval:

```csharp
List<Sutemeny> sutemenyek;
try {
    sutemenyek = new List<Sutemeny>()
    {
        new Keksz("Keksz", "Vajas keksz", 1200, 480, false, 22, 25, 12),
        new Torta("Torta", "Dobostorta", 12000, 3600, false, 280, 180, 12),
        new Muffin("Muffin", "Áfonyás muffin", 650, 350, false, 28, 35, "áfonya"),
        ...
    };
}
catch (Exception hiba) {
    Console.WriteLine($"Hibás adat a sütemények között: {hiba.Message}");
    Console.ReadKey();
    return;
}
```

- A lista típusa `List<Sutemeny>`, mégis `Keksz`, `Torta` és `Muffin` objektumokat teszünk bele. Ez azért lehetséges, mert mindhárom a `Sutemeny`-ből származik (lásd [Polimorfizmus](#polimorfizmus-többalakúság)).
- A kapcsos zárójelek közötti, vesszővel elválasztott elemek kerülnek a listába (ez ugyanaz, mintha egyenként `Add()`-dal tennénk bele őket).
- A létrehozás `try` blokkban van, mert a tulajdonságok `set`-je hibát dob, ha rossz adatot kap (pl. negatív árat). Ilyenkor a program kiírja a hibát, és leáll.

A konstruktorok paramétereinek sorrendje:

| # | Paraméter | Típus | Példa |
|---|---|---|---|
| 1 | típus | `string` | `"Keksz"` |
| 2 | név | `string` | `"Vajas keksz"` |
| 3 | alapár (Ft) | `int` | `1200` |
| 4 | kalória (kcal) | `int` | `480` |
| 5 | gluténmentes | `bool` | `false` |
| 6 | cukor (g) | `int` | `22` |
| 7 | készítési idő (perc) | `int` | `25` |
| 8 | saját adat | típustól függ | **Keksz** → darab/doboz (`int`), **Torta** → szeletszám (`int`), **Muffin** → töltelék (`string`, `"nincs"`, ha nincs) |

A program 10 süteménnyel dolgozik: 3 keksszel, 3 tortával és 4 muffinnal.

---

## 5. Alapfogalmak (OOP)

### Osztály és objektum
Az **osztály** egy „tervrajz” (pl. milyen adatai és műveletei vannak egy süteménynek).
Az **objektum** egy konkrét példány, amit a tervrajz alapján a `new` kulcsszóval hozunk létre, pl. `new Torta("Torta", "Dobostorta", ...)`.

### Absztrakt osztály (`abstract class`)
Olyan osztály, amiből **nem lehet közvetlenül objektumot létrehozni** – a `new Sutemeny(...)` fordítási hibát adna.
Csak arra való, hogy a közös részeket egy helyen leírjuk, és a gyerekosztályok ezt örököljék.
Logikus is: a valóságban sincs „csak úgy sütemény”, mindig valamilyen konkrét fajta (keksz, torta, muffin).

### Öröklés (`class Keksz : Sutemeny`)
A kettőspont jelenti, hogy a `Keksz` a `Sutemeny`-ből **származik**.
Így a `Keksz` automatikusan megkapja az ősosztály összes adattagját és metódusát (`Nev`, `AlapAr`, `Info()`, `Akcio()` …), ezeket nem kell újra megírni.

### Absztrakt metódus (`public abstract void Keszit();`)
Csak a „fejléce” van meg, **törzse nincs** (kapcsos zárójel helyett pontosvessző).
Azt jelenti: *minden süteményt el kell tudni készíteni, de hogy hogyan, azt az adott fajta dönti el.*
Minden gyerekosztály **köteles** megírni – ha kihagyná, a program nem fordulna le.

### Felülírás (`override`)
A gyerekosztály ezzel a kulcsszóval írja meg az ősosztály absztrakt metódusát:
```csharp
public override void Keszit()
{
    Console.WriteLine($"  {Nev}: tészta kinyújtása, kiszaggatás, sütés {KeszitesiIdoPerc} percig.");
}
```

### Konstruktor és `base(...)`
A **konstruktor** az a metódus, ami az objektum létrehozásakor lefut, és beállítja a kezdőértékeket. Neve megegyezik az osztály nevével, nincs visszatérési típusa.
A gyerekosztály konstruktora a `: base(...)` résszel meghívja az ősosztály konstruktorát, így a közös adatokat az ős állítja be, a gyerek csak a sajátját:
```csharp
public Keksz(string tipus, string nev, int alapAr, ..., int darabPerDoboz)
    : base(tipus, nev, alapAr, ...)
{
    DarabPerDoboz = darabPerDoboz;
}
```
A gyerekkonstruktor tehát megkapja az összes adatot paraméterként: a közöseket (`tipus`, `nev`, `alapAr`, …) változatlanul továbbadja a `base(...)`-nek, a sajátját (`darabPerDoboz`) pedig maga állítja be.

### Privát adattag + tulajdonság (`get` / `set`), adatellenőrzéssel
Minden adat két részből áll:
1. egy **privát adattagból** (kisbetűvel), ami ténylegesen tárolja az értéket – ehhez kívülről senki nem fér hozzá;
2. egy **publikus tulajdonságból** (nagybetűvel), amin keresztül kívülről olvasni és írni lehet.

```csharp
private int alapAr;

public int AlapAr
{
    get => alapAr;
    set
    {
        if (value < 0)
        {
            throw new ArgumentException($"Az ár nem lehet negatív: {value}");
        }
        alapAr = value;
    }
}
```
- A **`get`** visszaadja a privát adattag értékét. A `get => alapAr;` ugyanaz, mint a `get { return alapAr; }`, csak rövidebben.
- A **`set`** akkor fut le, amikor értéket adunk (pl. `AlapAr = 1000;`). Az új érték a **`value`** nevű változóban érkezik.
- A `set` **először ellenőrzi** az értéket, és csak akkor teszi be a privát adattagba, ha megfelel a feltételnek. Ha nem, a `throw` hibát (kivételt) dob, így rossz érték soha nem kerülhet az objektumba.
- Ezt hívják **egységbezárásnak**: az objektum maga vigyáz arra, hogy az adatai mindig helyesek legyenek.

Kívülről ugyanúgy használjuk, mint egy sima változót (`s.AlapAr`), a háttérben viszont mindig lefut az ellenőrzés.

Hogy egy `int` tulajdonságba ne kerülhessen szöveg, azt maga a C# biztosítja: ha egy `int` paraméter helyére szöveget írnánk (pl. `"ezer"`), a program le sem fordulna.

### Polimorfizmus (többalakúság)
A főprogram egyetlen `List<Sutemeny>` listában tárolja a kekszeket, tortákat és muffinokat is – ez azért lehetséges, mert mind `Sutemeny`.
Amikor egy ciklusban meghívjuk a `sutemenyek[i].Keszit()` metódust, a program **mindig az adott objektum saját változatát** futtatja: tortánál a torta, muffinnál a muffin `Keszit()`-jét.
Ugyanaz a hívás tehát típustól függően mást csinál.

---

## 6. A `Sutemeny` ősosztály

### Adattagok

Mindegyiknek van egy privát párja (pl. `AlapAr` → `alapAr`), a `set` pedig ellenőrzi az értéket:

| Tulajdonság | Típus | Jelentés | Mit enged be a `set`? |
|---|---|---|---|
| `Tipus` | `string` | a konstruktor paraméterként kapja meg; a főprogram ezzel dönti el, milyen fajta egy sütemény | csak `"Keksz"`, `"Torta"` vagy `"Muffin"` |
| `Nev` | `string` | név | nem lehet üres |
| `AlapAr` | `int` | ár forintban | nem lehet negatív (`>= 0`) |
| `Kaloria` | `int` | kalória | nem lehet negatív (`>= 0`) |
| `Glutenmentes` | `bool` | gluténmentes-e | bármi (egy `bool` csak `true`/`false` lehet) |
| `CukorGramm` | `int` | cukortartalom grammban | nem lehet negatív (`>= 0`) |
| `KeszitesiIdoPerc` | `int` | elkészítési idő percben | 0-nál nagyobb (`> 0`) |
| `Eladhato` | `bool` | eladható-e; létrehozáskor mindig `true` | bármi |

A két `bool` tulajdonságnál nincs mit ellenőrizni, ott a `set` egyszerűen beírja az értéket: `set => glutenmentes = value;`.

Mivel a konstruktor is a tulajdonságokon keresztül adja meg az értékeket (`AlapAr = alapAr;`), az ellenőrzés már az objektum létrehozásakor lefut.

### Kész (konkrét) metódusok
Ezek az ősosztályban **teljesen meg vannak írva**, minden gyerekosztály változtatás nélkül használja őket.

| Metódus | Mit csinál |
|---|---|
| `Info()` | Kiírja a sütemény összes adatát egy sorba. A `bool` értékeket szöveggé alakítja (`true` → „gluténmentes” / „eladható”). |
| `Akcio(int szazalek)` | Csökkenti az árat a megadott százalékkal: `AlapAr = AlapAr * (100 - szazalek) / 100`. Pl. 20% → az ár 80%-a marad. Csak 1 és 99 közötti százalékot fogad el, különben hibaüzenetet ír. |
| `CukorCsokkentes(int gramm)` | Csökkenti a cukrot a megadott grammal. Nem mehet 0 alá: ha több cukrot vonnánk le, mint amennyi van, csak a meglévőt vonja le. Mivel 1 g cukor kb. 4 kcal, a kalóriát is csökkenti `gramm * 4`-gyel (de legfeljebb 0-ig, hogy a `Kaloria` `set`-je ne dobjon hibát). Nem pozitív számra hibaüzenetet ír. |
| `TiltEladas()` | Az `Eladhato` értékét `false`-ra állítja. |

### Absztrakt metódusok
`Keszit()`, `Diszit()`, `MinosegEllenorzes()` – csak a fejlécük van az ősosztályban, a gyerekosztályok írják meg őket.
A `MinosegEllenorzes()` `bool`-t ad vissza: `true`, ha a sütemény megfelel, `false`, ha nem.

---

## 7. A gyerekosztályok

Mindhárom gyerekosztály:
- örököl a `Sutemeny`-ből,
- kap egy **saját, csak rá jellemző adattagot**,
- megírja a 3 absztrakt metódust `override`-dal.

| Osztály | Saját adattag | `Keszit()` | `Diszit()` | `MinosegEllenorzes()` – mikor felel meg? |
|---|---|---|---|---|
| `Keksz` | `DarabPerDoboz` (`int`) | tészta kinyújtása, kiszaggatás, sütés | porcukorral megszórva | legfeljebb **30 g cukor** ÉS legalább **6 db/doboz** |
| `Torta` | `Szelet` (`int`) | piskóta, krém, rétegezés | bevonás, csokoládé díszítés | legalább **8 szelet** ÉS egy szelet legfeljebb **450 kcal** (`Kaloria / Szelet`) |
| `Muffin` | `Toltelek` (`string`) | massza, formába töltés, sütés | ha nincs töltelék: tejszínhab, különben a töltelék nevét írja ki | legfeljebb **400 kcal** ÉS legfeljebb **35 g cukor** |

A saját adattagok is privát adattag + ellenőrző tulajdonság párok:

| Tulajdonság | Privát adattag | Mit enged be a `set`? |
|---|---|---|
| `DarabPerDoboz` | `darabPerDoboz` | 0-nál nagyobb |
| `Szelet` | `szelet` | 0-nál nagyobb |
| `Toltelek` | `toltelek` | nem lehet üres (ha nincs töltelék, az értéke `"nincs"`) |

A `Torta` feltételénél a `Szelet >= 8` van elöl. Az `&&` operátor balról jobbra értékel, és ha az első rész hamis, a másodikat már ki sem számolja – így 0 szeletes tortánál sem lesz nullával osztás.

A `Muffin.Diszit()` egy `if–else` elágazással dönt arról, hogy van-e töltelék.

---

## 8. A főprogram feladatai (`Program.cs`)

A `Main` metódus sorban megoldja a feladatokat. Mindegyik mellett ott van, melyik **programozási tételt** használja.

| # | Feladat | Programozási tétel / technika |
|---|---|---|
| 1 | A sütemények létrehozása egy `List<Sutemeny>` listában | lista feltöltése `new`-val (lásd [4. pont](#4-az-adatok-létrehozása)) |
| 2 | Hány sütemény van | `sutemenyek.Count` |
| 3 | Mindegyik elkészítése, díszítése, minőségellenőrzése; ha nem felel meg → `TiltEladas()` | bejárás `for` ciklussal + polimorfizmus |
| 4 | Az összes sütemény adatainak kiírása | bejárás, `Info()` |
| 5 | Átlagos kalória | **összegzés**, majd osztás a darabszámmal |
| 6 | A legdrágább sütemény | **maximumkiválasztás** |
| 7 | Van-e gluténmentes torta | **eldöntés** (`while` ciklus) |
| 8 | Gluténmentes és eladható sütemények listája | **kiválogatás** |
| 9 | Típusonként hány darab van | **megszámlálás** (3 külön számlálóval) |
| 10 | Akció a tortákra, a százalékot a felhasználó adja meg | bekérés ellenőrzéssel, `Akcio()` |
| 11 | A muffinok cukrának csökkentése 10 grammal | `CukorCsokkentes()` |
| 12 | A legolcsóbb **eladható** sütemény | **feltételes minimumkiválasztás** |

### 5. Összegzés és átlag
```csharp
int osszKaloria = 0;
for (int i = 0; i < sutemenyek.Count; i++)
{
    osszKaloria = osszKaloria + sutemenyek[i].Kaloria;
}
double atlag = (double)osszKaloria / sutemenyek.Count;
```
A `(double)` átalakítás azért kell, mert két `int` osztásánál a C# levágná a tizedeseket (pl. `7 / 2 = 3`). A `Math.Round(atlag, 1)` egy tizedesjegyre kerekít.

### 6. Maximumkiválasztás
Az első elemet tekintjük legnagyobbnak (`maxIndex = 0`), majd a többivel összehasonlítjuk; ha nagyobbat találunk, megjegyezzük az indexét. Az indexet tároljuk, nem az értéket, így a végén a nevét és az árát is ki tudjuk írni.

### 7. Eldöntés
```csharp
int j = 0;
while (j < sutemenyek.Count && !(sutemenyek[j].Tipus == "Torta" && sutemenyek[j].Glutenmentes))
{
    j++;
}
```
Addig lépünk, amíg el nem fogy a lista **vagy** meg nem találjuk, amit keresünk. Ha `j < sutemenyek.Count`, akkor találtunk (és `sutemenyek[j]` az első ilyen), különben nincs ilyen.
Azért `while` és nem `for`, mert az első találatnál meg kell állni, felesleges tovább keresni.

### 8. Kiválogatás
Végigmegyünk a listán, és csak azokat írjuk ki, amelyekre igaz a feltétel (`Glutenmentes && Eladhato`).

### 9. Megszámlálás
Három számláló (`kekszDb`, `tortaDb`, `muffinDb`), mindegyik 0-ról indul, és a `Tipus` alapján a megfelelőt növeljük `++`-szal.

### 10. Akció bekéréssel
A százalékot a felhasználó adja meg. A bekérés addig ismétlődik, amíg érvényes számot (1–99) nem kap (részletek a [Hibakezelés](#9-hibakezelés) részben). Utána csak a tortákon (`Tipus == "Torta"`) hívjuk meg az `Akcio()`-t, és kiírjuk a régi és az új árat.

### 12. Feltételes minimumkiválasztás
Itt csak az **eladható** süteményekből keressük a legolcsóbbat. Mivel nem biztos, hogy az első elem eladható, a `minIndex` értéke kezdetben `-1` (= „még nem találtunk”). Az első eladhatót mindenképp elfogadjuk, utána csak akkor cseréljük, ha olcsóbbat találunk. Ha a végén is `-1`, akkor egyik sem eladható.

---

## 9. Hibakezelés

A hibakezelés `try – catch` blokkokkal történik: a `try` részben lévő kód fut, és ha közben hiba (**kivétel**) keletkezik, a program nem áll le, hanem a megfelelő `catch` ágra ugrik.

| Hol? | Milyen hiba lehet? | Mit csinál a program? |
|---|---|---|
| A lista létrehozása | egy sütemény rossz adatot kap (pl. negatív ár, 0 szelet, üres név) → a tulajdonság `set`-je hibát dob (`throw`) | a `catch (Exception hiba)` ág kiírja a `hiba.Message` szövegét (pl. „Az ár nem lehet negatív: -500”), és a program leáll |
| Százalék bekérése | nem számot írt be → `FormatException` | „Ez nem szám, próbáld újra!” és újra kérdez |
| Százalék bekérése | számot írt, de nem 1–99 között | „A számnak 1 és 99 között kell lennie!” és újra kérdez |
| Százalék bekérése | nincs bemenet (`ReadLine()` → `null`) → `ArgumentNullException` | 10%-ot használ, hogy ne legyen végtelen ciklus |
| `Akcio()` / `CukorCsokkentes()` | rossz paraméter | hibaüzenetet ír, és nem módosít semmit |
| 12. feladat | egyik sütemény sem eladható | `minIndex == -1` → kiírja, hogy nincs ilyen |

A bekérés felépítése (rövidítve):
```csharp
bool jo = false;
while (!jo)
{
    try
    {
        szazalek = int.Parse(Console.ReadLine());
        if (szazalek >= 1 && szazalek <= 99) jo = true;
        else Console.WriteLine("  A számnak 1 és 99 között kell lennie!");
    }
    catch (FormatException)
    {
        Console.WriteLine("  Ez nem szám, próbáld újra!");
    }
}
```
Az `int.Parse()` a beírt szövegből egész számot csinál; ha nem számot írtak be, `FormatException` hibát dob.
A `jo` változó csak akkor lesz `true`, ha a szám érvényes, addig a ciklus újra és újra kérdez.

---

## 10. Egyéb C# tudnivalók a kódból

- **Szövegbe illesztés (`$"..."`)**: a `$` jel után a kapcsos zárójelbe írt változók értéke kerül a szövegbe:
  ```csharp
  Console.WriteLine($"A legdrágább: {sutemenyek[maxIndex].Nev} ({sutemenyek[maxIndex].AlapAr} Ft)");
  ```
- **`Console.OutputEncoding = Encoding.UTF8;`** – enélkül az ékezetes betűk (á, é, ő, ű) hibásan jelenhetnek meg a konzolon.
- **`List<Sutemeny>`** – dinamikus méretű lista: a `Count` megadja az elemek számát, a `sutemenyek[i]` az i-edik elem (0-tól számozva).
- **`&&` (és), `||` (vagy), `!` (nem)** – logikai operátorok a feltételekben.
- **`Console.ReadKey()`** – a program végén megvárja egy gomb lenyomását, hogy a konzolablak ne záródjon be azonnal.
- **`using`-ok** – a `using System.Collections.Generic;` a `List`-hez, a `using System.Text;` az `Encoding`-hoz kell.

---

## 11. Példa kimenet

(20%-os kedvezménnyel futtatva, rövidítve)

```
1. feladat: A sütemények listája elkészült.

2. feladat: A cukrászdában 10 féle sütemény van.

3. feladat: Elkészítés és minőségellenőrzés
  Vajas keksz: tészta kinyújtása, kiszaggatás, sütés 25 percig.
  Vajas keksz: porcukorral megszórva.
  ...
  -> Csokis keksz nem felelt meg, nem adható el!
  ...
  -> Sacher-torta nem felelt meg, nem adható el!
  ...
  -> Csokis muffin nem felelt meg, nem adható el!

4. feladat: A sütemények adatai
  Keksz: Vajas keksz, 1200 Ft, 480 kcal, 22 g cukor, 25 perc, glutént tartalmaz, eladható
  ...

5. feladat: Az átlagos kalóriatartalom: 1347 kcal

6. feladat: A legdrágább: Dobostorta (12000 Ft)

7. feladat: Van gluténmentes torta: Répatorta

8. feladat: Gluténmentes és eladható sütemények:
  - Zabpelyhes keksz
  - Répatorta
  - Banános muffin
  - Málnás muffin

9. feladat: Keksz: 3 db, Torta: 3 db, Muffin: 4 db

10. feladat: Torta akció
  Hány százalék kedvezmény legyen (1-99)? abc
  Ez nem szám, próbáld újra!
  Hány százalék kedvezmény legyen (1-99)? 20
  Dobostorta: 12000 Ft -> 9600 Ft
  Sacher-torta: 11000 Ft -> 8800 Ft
  Répatorta: 9500 Ft -> 7600 Ft

11. feladat: A muffinok cukrának csökkentése 10 grammal
  Áfonyás muffin: 18 g cukor, 310 kcal
  ...

12. feladat: A legolcsóbb eladható: Banános muffin (600 Ft)
```

Miért nem felelt meg a három sütemény?
- **Csokis keksz**: 34 g cukor > 30 g
- **Sacher-torta**: 4200 kcal / 8 szelet = 525 kcal/szelet > 450
- **Csokis muffin**: 430 kcal > 400
