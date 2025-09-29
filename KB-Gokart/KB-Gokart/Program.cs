using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Linq;

class GokartHelyszin
{
    public string Nev { get; set; }
    public string Cim { get; set; }
    public string Telefon { get; set; }
    public string Weboldal { get; set; }

    public GokartHelyszin(string nev, string cim, string telefon, string weboldal)
    {
        Nev = nev;
        Cim = cim;
        Telefon = telefon;
        Weboldal = weboldal;
    }

    public void KiirAdatok()
    {
        Console.WriteLine("===== Gokartpálya adatai =====");
        Console.WriteLine($"Név: {Nev}");
        Console.WriteLine($"Cím: {Cim}");
        Console.WriteLine($"Telefon: {Telefon}");
        Console.WriteLine($"Weboldal: {Weboldal}");
        Console.WriteLine("==============================\n");
    }
}

class Versenyzo
{
    public string VezetekNev { get; set; }
    public string KeresztNev { get; set; }
    public DateTime SzuletesiDatum { get; set; }
    public bool Elmulte18 { get; set; }
    public string Azonosito { get; set; }
    public string Email { get; set; }

    public Versenyzo(string vezetek, string kereszt, DateTime szuletesi)
    {
        VezetekNev = vezetek;
        KeresztNev = kereszt;
        SzuletesiDatum = szuletesi;

        Elmulte18 = CalculateOver18(SzuletesiDatum, DateTime.Today);
        Azonosito = GenerateAzonosito();
        Email = $"{RemoveAccents(VezetekNev).ToLower()}.{RemoveAccents(KeresztNev).ToLower()}@gmail.com";
    }

    private bool CalculateOver18(DateTime dob, DateTime now)
    {
        int age = now.Year - dob.Year;
        if (now < dob.AddYears(age)) age--;
        return age >= 18;
    }

    private string GenerateAzonosito()
    {
        string teljesNev = RemoveAccents(VezetekNev + KeresztNev);
        return $"GO-{teljesNev}-{SzuletesiDatum:yyyyMMdd}";
    }

    private string RemoveAccents(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return input;
        var normalized = input.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();
        foreach (var c in normalized)
        {
            var cat = CharUnicodeInfo.GetUnicodeCategory(c);
            if (cat != UnicodeCategory.NonSpacingMark) sb.Append(c);
        }
        return sb.ToString().Normalize(NormalizationForm.FormC);
    }

    public override string ToString()
    {
        return $"{VezetekNev} {KeresztNev} | {SzuletesiDatum:yyyy.MM.dd} | Elmúlt 18: {Elmulte18} | ID: {Azonosito} | Email: {Email}";
    }
}

class Foglalas
{
    public DateTime Idopont { get; set; }
    public int Ora { get; set; }
    public List<Versenyzo> Versenyzok { get; set; }

    public Foglalas(DateTime idopont, int ora)
    {
        Idopont = idopont;
        Ora = ora;
        Versenyzok = new List<Versenyzo>();
    }

    public bool HozzaadVersenyzo(Versenyzo v)
    {
        if (Versenyzok.Count >= 20) return false;
        Versenyzok.Add(v);
        return true;
    }

    public void KiirFoglalas()
    {
        Console.WriteLine($"{Idopont:yyyy.MM.dd HH}:00 - {Idopont.AddHours(Ora):HH}:00 | {Versenyzok.Count} versenyző");
        foreach (var v in Versenyzok)
            Console.WriteLine($"   {v.Azonosito}");
    }
}

class Program
{
    static void Main()
    {
        // --- Gokarthelyszín létrehozása ---
        GokartHelyszin helyszin = new GokartHelyszin(
            "SpeedRacer Gokartpálya",
            "7632 Pécs, Versenypálya utca 67.",
            "+36-30-555-1234",
            "speedracer-gokart.hu"
        );

        // --- Nevek beolvasása fájlból ---
        List<string> vezetekNevek = new List<string>();
        using (var sr = new System.IO.StreamReader("vezeteknevek.txt"))
        {
            string content = sr.ReadToEnd();
            foreach (var item in content.Split(','))
            {
                string nev = item.Trim().Trim('\'');
                if (!string.IsNullOrEmpty(nev)) vezetekNevek.Add(nev);
            }
        }

        List<string> keresztNevek = new List<string>();
        using (var sr = new System.IO.StreamReader("keresztnevek.txt"))
        {
            string content = sr.ReadToEnd();
            foreach (var item in content.Split(','))
            {
                string nev = item.Trim().Trim('\'');
                if (!string.IsNullOrEmpty(nev)) keresztNevek.Add(nev);
            }
        }

        // --- Versenyzők generálása ---
        Random rnd = new Random();
        int versenyzoSzam = rnd.Next(50, 100); // több versenyző, hogy legyen kivel foglalni
        List<Versenyzo> versenyzok = new List<Versenyzo>();

        for (int i = 0; i < versenyzoSzam; i++)
        {
            string vezetek = vezetekNevek[rnd.Next(vezetekNevek.Count)];
            string kereszt = keresztNevek[rnd.Next(keresztNevek.Count)];
            int ev = rnd.Next(1970, 2016);
            int honap = rnd.Next(1, 13);
            int nap = rnd.Next(1, DateTime.DaysInMonth(ev, honap) + 1);
            DateTime szuletesi = new DateTime(ev, honap, nap);
            versenyzok.Add(new Versenyzo(vezetek, kereszt, szuletesi));
        }

        // --- Foglalási táblázat létrehozása ---
        Dictionary<DateTime, Foglalas> foglalasok = new Dictionary<DateTime, Foglalas>();
        DateTime ma = DateTime.Today;
        DateTime honapVege = new DateTime(ma.Year, ma.Month, DateTime.DaysInMonth(ma.Year, ma.Month));

        for (DateTime nap = ma; nap <= honapVege; nap = nap.AddDays(1))
        {
            for (int ora = 8; ora < 19; ora++)
            {
                DateTime idopont = new DateTime(nap.Year, nap.Month, nap.Day, ora, 0, 0);
                foglalasok[idopont] = new Foglalas(idopont, 1);
            }
        }

        // --- Alapértelmezett random foglalások generálása ---
        int randomFoglalasok = rnd.Next(20, 50);
        for (int i = 0; i < randomFoglalasok; i++)
        {
            DateTime randomNap = ma.AddDays(rnd.Next((honapVege - ma).Days + 1));
            int ora = rnd.Next(8, 19);
            DateTime idopont = new DateTime(randomNap.Year, randomNap.Month, randomNap.Day, ora, 0, 0);

            Versenyzo randomVersenyzo = versenyzok[rnd.Next(versenyzok.Count)];
            foglalasok[idopont].HozzaadVersenyzo(randomVersenyzo);
        }

        // --- Menü ---
        int valasztas = -1;
        while (valasztas != 0)
        {
            Console.WriteLine("\n===== FŐMENÜ =====");
            Console.WriteLine("1. Pályaadatok megjelenítése");
            Console.WriteLine("2. Versenyzők listázása");
            Console.WriteLine("3. Foglalások megjelenítése");
            Console.WriteLine("4. Új foglalás készítése");
            Console.WriteLine("0. Kilépés");
            Console.Write("Választás: ");

            if (!int.TryParse(Console.ReadLine(), out valasztas)) valasztas = -1;
            Console.Clear();

            switch (valasztas)
            {
                case 1:
                    helyszin.KiirAdatok();
                    break;

                case 2:
                    Console.WriteLine("===== Versenyzők =====");
                    for (int i = 0; i < versenyzok.Count; i++)
                        Console.WriteLine($"{i + 1}. {versenyzok[i]}");
                    break;

                case 3:
                    Console.WriteLine("===== Foglalások =====");
                    foreach (var kv in foglalasok.OrderBy(f => f.Key))
                    {
                        Console.ForegroundColor = kv.Value.Versenyzok.Count > 0 ? ConsoleColor.Red : ConsoleColor.Green;
                        Console.WriteLine($"{kv.Key:yyyy.MM.dd HH}:00 - {kv.Key.AddHours(1):HH}:00 | {kv.Value.Versenyzok.Count} versenyző");
                    }
                    Console.ResetColor();
                    break;

                case 4:
                    Console.WriteLine("===== Új foglalás =====");
                    for (int i = 0; i < versenyzok.Count; i++)
                        Console.WriteLine($"{i + 1}. {versenyzok[i].Azonosito}");

                    Console.Write("Válassz versenyző sorszámot: ");
                    int sorszam = int.Parse(Console.ReadLine());
                    Versenyzo kivalasztott = versenyzok[sorszam - 1];

                    Console.Write("Foglalás dátuma (yyyy.MM.dd): ");
                    DateTime datum = DateTime.ParseExact(Console.ReadLine(), "yyyy.MM.dd", CultureInfo.InvariantCulture);

                    Console.Write("Kezdő óra (8-18): ");
                    int kezdoOra = int.Parse(Console.ReadLine());

                    Console.Write("Időtartam (1-2 óra): ");
                    int tartam = int.Parse(Console.ReadLine());

                    for (int o = 0; o < tartam; o++)
                    {
                        DateTime fogIdopont = new DateTime(datum.Year, datum.Month, datum.Day, kezdoOra + o, 0, 0);
                        if (foglalasok.ContainsKey(fogIdopont))
                            foglalasok[fogIdopont].HozzaadVersenyzo(kivalasztott);
                    }

                    Console.WriteLine("Foglalás sikeresen rögzítve!");
                    break;

                case 0:
                    Console.WriteLine("Kilépés...");
                    break;

                default:
                    Console.WriteLine("Érvénytelen választás!");
                    break;
            }
        }
    }
}
