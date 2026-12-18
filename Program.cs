using BibliotecaApp;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace BibliotecaApp
{
    internal class Program
    {
        static Biblioteca biblioteca = Biblioteca.Instance();

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            IncarcaDateTest();
            bool iesire = false;

            while (!iesire)
            {
                AfiseazaMeniu();
                string optiune = Citeste("Optiune");
                Console.WriteLine();

                switch (optiune)
                {
                    case "1": AdaugaMembru(); break;
                    case "2": AdaugaCarte(); break;
                    case "3": AdaugaRevista(); break;
                    case "4": EliminaElem(); break;
                    case "5": ImprumutaElemente(); break;
                    case "6": ReturneazaElem(); break;
                    case "7": PlaseazaRetinere(); break;
                    case "8": AnuleazaRetinere(); break;
                    case "9": CautaMembru(); break;
                    case "10": CautaElem(); break;
                    case "11": PlatestePenalizare(); break;
                    case "12": TranzactiiMembru(); break;
                    case "13": ToateTranzactiile(); break;
                    case "14": AfiseazaCatalog(); break;
                    case "15": AfiseazaMembri(); break;
                    case "0": iesire = true; break;
                    default: Console.WriteLine("Optiune invalida."); break;
                }

                if (!iesire)
                {
                    Console.WriteLine("\nApasa Enter pentru a continua...");
                    Console.ReadLine();
                    Console.Clear();
                }
            }
        }

        // ---------------- meniu si citire ----------------

        static void AfiseazaMeniu()
        {
            Console.WriteLine("=========== BIBLIOTECA ===========");
            Console.WriteLine(" 1. Adauga membru");
            Console.WriteLine(" 2. Adauga carte");
            Console.WriteLine(" 3. Adauga revista");
            Console.WriteLine(" 4. Elimina element");
            Console.WriteLine(" 5. Imprumuta elemente");
            Console.WriteLine(" 6. Returneaza element");
            Console.WriteLine(" 7. Plaseaza retinere");
            Console.WriteLine(" 8. Anuleaza retinere");
            Console.WriteLine(" 9. Cauta membru");
            Console.WriteLine("10. Cauta element");
            Console.WriteLine("11. Plateste penalizare");
            Console.WriteLine("12. Tranzactiile unui membru");
            Console.WriteLine("13. Toate tranzactiile");
            Console.WriteLine("14. Afiseaza catalogul");
            Console.WriteLine("15. Afiseaza membrii");
            Console.WriteLine(" 0. Iesire");
            Console.WriteLine("==================================");
        }

        static string Citeste(string mesaj)
        {
            Console.Write(mesaj + ": ");
            string s = Console.ReadLine();
            return s == null ? "" : s.Trim();
        }

        static int CitesteInt(string mesaj)
        {
            while (true)
            {
                int n;
                if (int.TryParse(Citeste(mesaj), out n) && n > 0) return n;
                Console.WriteLine("Introdu un numar intreg pozitiv.");
            }
        }

        static decimal CitesteSuma(string mesaj)
        {
            while (true)
            {
                string s = Citeste(mesaj).Replace(',', '.');
                decimal d;
                if (decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out d) && d > 0)
                    return d;
                Console.WriteLine("Introdu o suma pozitiva (ex. 12.50).");
            }
        }

        // Enter = data de azi
        static DateTime CitesteDataReturnare()
        {
            while (true)
            {
                string s = Citeste("Data returnarii (zz.ll.aaaa, Enter = azi)");
                if (s == "") return DateTime.Now;

                DateTime d;
                if (DateTime.TryParseExact(s, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out d))
                    return d;
                Console.WriteLine("Format invalid. Exemplu: 25.12.2026");
            }
        }

        static string Lei(decimal suma)
        {
            return suma.ToString("0.00", CultureInfo.InvariantCulture) + " lei";
        }

        static bool CitesteDaNu(string mesaj)
        {
            string raspuns = Citeste(mesaj).ToLower();
            return raspuns == "da" || raspuns == "d";
        }

        // ---------------- use-case-uri ----------------

        static void AdaugaMembru()
        {
            string nume = Citeste("Nume");
            string adresa = Citeste("Adresa");
            string telefon = Citeste("Telefon");

            Rezultat<Membru> rez = biblioteca.AdaugaMembru(nume, adresa, telefon);
            if (rez.Succes)
                Console.WriteLine("Membru adaugat: " + rez.Valoare.GetNume() + " (ID " + rez.Valoare.GetID() + ")");
            else
                Console.WriteLine(rez.Mesaj);
        }

        static void AdaugaCarte()
        {
            string titlu = Citeste("Titlu");
            string autor = Citeste("Autor");
            bool inSala = CitesteDaNu("Disponibila doar in sala de lectura? (da/nu)");
            bool cuTaxa = CitesteDaNu("Cu taxa de imprumut (" + Lei(AbstractElemFactory.TAXA) + ")? (da/nu)");

            ParamFactory pfc = new CarteParamFactory(titlu, autor, inSala, cuTaxa ? AbstractElemFactory.TAXA : 0m);
            AfiseazaElemAdaugat(biblioteca.AdaugaElem(pfc));
        }

        static void AdaugaRevista()
        {
            string titlu = Citeste("Titlu");
            bool inSala = CitesteDaNu("Disponibila doar in sala de lectura? (da/nu)");
            bool cuTaxa = CitesteDaNu("Cu taxa de imprumut (" + Lei(AbstractElemFactory.TAXA) + ")? (da/nu)");

            ParamFactory pfr = new RevistaParamFactory(titlu, inSala, cuTaxa ? AbstractElemFactory.TAXA : 0m);
            AfiseazaElemAdaugat(biblioteca.AdaugaElem(pfr));
        }

        static void AfiseazaElemAdaugat(Rezultat<AbstractElem> rez)
        {
            if (rez.Succes)
                Console.WriteLine("Adaugat: " + Nume(rez.Valoare) + " (ID " + rez.Valoare.GetID() + ")");
            else
                Console.WriteLine(rez.Mesaj);
        }

        static void EliminaElem()
        {
            string idElem = Citeste("ID element");
            Rezultat rez = biblioteca.EliminaElem(idElem);
            Console.WriteLine(rez.Mesaj);
        }

        // returneaza membrul sau null daca utilizatorul a anulat (0)
        static Membru CitesteMembruExistent()
        {
            while (true)
            {
                string id = Citeste("ID membru (0 = anulare)");
                if (id == "0") return null;

                Membru m = biblioteca.CautaMembru(id);
                if (m != null) return m;
                Console.WriteLine("ID membru gresit.");
            }
        }

        // returneaza elementul sau null daca utilizatorul a anulat (0)
        static AbstractElem CitesteElemExistent()
        {
            while (true)
            {
                string id = Citeste("ID element (0 = anulare)");
                if (id == "0") return null;

                AbstractElem e = biblioteca.CautaElem(id);
                if (e != null) return e;
                Console.WriteLine("ID element gresit.");
            }
        }

        static string Nume(AbstractElem e)
        {
            return e.GetTip() + " '" + e.GetTitlu() + "'";
        }

        static void ImprumutaElemente()
        {
            Membru m = CitesteMembruExistent();
            if (m == null) return;                       // Anulare

            bool continua = true;
            while (continua)
            {
                AbstractElem e = CitesteElemExistent();
                if (e == null) return;                   // Anulare

                ProceseazaImprumut(m, e);
                continua = CitesteDaNu("Mai doreste membrul alte elemente? (da/nu)");
            }
        }

        static void ProceseazaImprumut(Membru m, AbstractElem e)
        {
            // element indisponibil: lasam Biblioteca sa spuna motivul
            if (e.EsteImprumutat())
            {
                Console.WriteLine(biblioteca.ImprumutaElem(e.GetID(), m.GetID(), false, false).Mesaj);
                return;
            }

            bool inSala = e.EsteInSala();
            if (inSala)
            {
                Console.WriteLine(Nume(e) + " este acum in sala de lectura si ramane indisponibil pana la returnare (de returnat in aceeasi zi).");
                if (!CitesteDaNu("Membrul doreste sa-l citeasca in sala? (da/nu)"))
                {
                    Console.WriteLine("Operatie anulata.");
                    return;
                }
            }

            bool taxaPlatita = false;
            decimal taxa = e.GetTaxaTotala();
            if (taxa > 0)
            {
                Console.WriteLine(Nume(e) + " are taxa: " + Lei(taxa) + ".");
                taxaPlatita = CitesteDaNu("Membrul plateste taxa acum? (da/nu)");
                if (!taxaPlatita)
                {
                    Console.WriteLine("Operatie anulata: taxa nu a fost platita.");
                    return;
                }
            }

            RezultatImprumut rez = biblioteca.ImprumutaElem(e.GetID(), m.GetID(), inSala, taxaPlatita);
            if (!rez.Succes)
            {
                Console.WriteLine(rez.Mesaj);
                return;
            }

            if (inSala)
                Console.WriteLine(Nume(e) + " este acum in sala de lectura si ramane indisponibil pana la returnare.");
            else
                Console.WriteLine("Imprumut inregistrat: " + Nume(e) + ", de returnat pana la " +
                                  rez.Valoare.GetDataLimita().ToString("dd.MM.yyyy"));

            if (rez.Taxa > 0)
                Console.WriteLine("Taxa incasata: " + Lei(rez.Taxa));
        }

        static void ReturneazaElem()
        {
            string idElem = Citeste("ID element");
            DateTime data = CitesteDataReturnare();

            RezultatReturnare rez = biblioteca.ReturneazaElem(idElem, data);
            Console.WriteLine(rez.Mesaj);
            if (!rez.Succes) return;

            if (rez.ArePenalizare)
            {
                Console.WriteLine("Intarziere: " + rez.ZileIntarziere + " zile.");
                Console.WriteLine("Penalizare adaugata membrului: " + Lei(rez.Penalizare) +
                                  (rez.PenalizareDublata ? " (dublata, elementul are retineri)" : ""));
            }

            if (rez.MembruNotificat != null)
                Console.WriteLine("Retinere procesata, membru notificat: " + rez.MembruNotificat.GetNume());
        }

        static void PlaseazaRetinere()
        {
            Membru m = CitesteMembruExistent();
            if (m == null) return;

            AbstractElem e = CitesteElemExistent();
            if (e == null) return;

            Rezultat verificare = biblioteca.VerificaRetinere(m.GetID(), e.GetID());
            if (!verificare.Succes)
            {
                Console.WriteLine(verificare.Mesaj);
                return;
            }

            if (e.GetTaxaTotala() > 0)
            {
                Console.WriteLine(Nume(e) + " are taxa de imprumut: " + Lei(e.GetTaxaTotala()) +
                                  ", care se plateste la imprumut, nu la plasarea retinerii.");
                if (!CitesteDaNu("Membrul doreste totusi sa plaseze retinerea? (da/nu)"))
                {
                    Console.WriteLine("Operatie anulata.");
                    return;
                }
            }

            int nrZile = CitesteInt("Numar zile dupa care elementul nu mai este dorit");

            Rezultat<Retinere> rez = biblioteca.PlaseazaRetinere(m.GetID(), e.GetID(), nrZile);
            Console.WriteLine(rez.Succes ? "Retinere plasata." : rez.Mesaj);
        }

        static void AnuleazaRetinere()
        {
            string idMembru = Citeste("ID membru");
            string idElem = Citeste("ID element");

            Rezultat rez = biblioteca.AnuleazaRetinere(idElem, idMembru);
            Console.WriteLine(rez.Succes ? "Retinerea a fost anulata." : rez.Mesaj);
        }

        static void CautaMembru()
        {
            string idMembru = Citeste("ID membru");
            Membru m = biblioteca.CautaMembru(idMembru);
            if (m == null)
            {
                Console.WriteLine("Membrul nu exista.");
                return;
            }

            Console.WriteLine("Membru: " + m.GetNume() + " (ID " + m.GetID() + ")");
            Console.WriteLine("Adresa: " + m.GetAdresa());
            Console.WriteLine("Telefon: " + m.GetNrTelefon());
            Console.WriteLine("Penalizare datorata: " + Lei(m.GetPenalizare()));

            List<string> notificari = m.GetNotificari();
            if (notificari.Count > 0)
            {
                Console.WriteLine("Notificari:");
                foreach (string n in notificari)
                    Console.WriteLine("  - " + n);
            }

            List<Imprumut> imprumuturi = m.GetImprumuturi();
            if (imprumuturi.Count == 0)
            {
                Console.WriteLine("Nu are elemente imprumutate.");
                return;
            }

            Console.WriteLine("Elemente imprumutate:");
            foreach (Imprumut i in imprumuturi)
            {
                string termen = i.GetInSala()
                    ? "in sala de lectura (de returnat in aceeasi zi)"
                    : "de returnat pana la " + i.GetDataLimita().ToString("dd.MM.yyyy");
                Console.WriteLine("  - " + Nume(i.GetElem()) + " (ID " + i.GetElem().GetID() + "), " + termen);
            }
        }

        static void CautaElem()
        {
            string idElem = Citeste("ID element");
            AbstractElem e = biblioteca.CautaElem(idElem);
            if (e == null)
            {
                Console.WriteLine("Elementul nu exista.");
                return;
            }

            FormatAfisare format = new FormatAfisare();
            e.Accept(format);
            Console.Write(format.GetText());

            Console.WriteLine("Are retineri: " + (e.AreRetineri() ? "da" : "nu"));
        }

        static void PlatestePenalizare()
        {
            string idMembru = Citeste("ID membru");
            Membru m = biblioteca.CautaMembru(idMembru);
            if (m == null)
            {
                Console.WriteLine("Membrul nu exista.");
                return;
            }

            Console.WriteLine("Penalizare datorata: " + Lei(m.GetPenalizare()));
            if (m.GetPenalizare() <= 0) return;

            decimal suma = CitesteSuma("Suma platita");
            Rezultat rez = biblioteca.PlatestePenalizare(idMembru, suma);

            if (rez.Succes)
                Console.WriteLine("Plata inregistrata. Ramas de plata: " + Lei(m.GetPenalizare()));
            else
                Console.WriteLine(rez.Mesaj);
        }

        static void TranzactiiMembru()
        {
            string idMembru = Citeste("ID membru");
            List<Tranzactie> lista = biblioteca.GetTranzactii(idMembru);

            if (lista == null)
            {
                Console.WriteLine("Membrul nu exista.");
                return;
            }

            AfiseazaTranzactii(lista);
        }

        static void ToateTranzactiile()
        {
            AfiseazaTranzactii(biblioteca.GetToateTranzactiile());
        }

        static void AfiseazaTranzactii(List<Tranzactie> lista)
        {
            if (lista.Count == 0)
            {
                Console.WriteLine("Nu exista tranzactii.");
                return;
            }

            foreach (Tranzactie t in lista)
                Console.WriteLine(t);
        }

        static void AfiseazaCatalog()
        {
            Console.WriteLine("Format de afisare:");
            Console.WriteLine("1. Detaliat");
            Console.WriteLine("2. Compact");
            string optiune = Citeste("Format");

            string text;
            if (optiune == "1")
            {
                FormatAfisare format = new FormatAfisare();
                biblioteca.ParcurgeCatalog(format);
                text = format.GetText();
            }
            else if (optiune == "2")
            {
                FormatCompact format = new FormatCompact();
                biblioteca.ParcurgeCatalog(format);
                text = format.GetText();
            }
            else
            {
                Console.WriteLine("Format invalid.");
                return;
            }

            Console.WriteLine(text == "" ? "Catalogul este gol." : text);
        }
        static void AfiseazaMembri()
        {
            List<Membru> lista = biblioteca.GetMembri();
            if (lista.Count == 0) { Console.WriteLine("Nu exista membri."); return; }

            foreach (Membru m in lista)
                Console.WriteLine("[" + m.GetID() + "] " + m.GetNume() +
                                  " | tel: " + m.GetNrTelefon() +
                                  " | adresa: " + m.GetAdresa() +
                                  " | imprumuturi: " + m.GetImprumuturi().Count +
                                  " | penalizare: " + Lei(m.GetPenalizare()));
        }

        static void IncarcaDateTest()
        {
            biblioteca.AdaugaMembru("Ion Popescu", "Str. Republicii 10", "0740111222");
            biblioteca.AdaugaMembru("Maria Ionescu", "Bd. Decebal 25", "0740333444");
            biblioteca.AdaugaMembru("Andrei Pop", "Str. Clujului 5", "0740555666");

            biblioteca.AdaugaElem(new CarteParamFactory("Ion", "Liviu Rebreanu", false, 0m));
            biblioteca.AdaugaElem(new CarteParamFactory("Morometii", "Marin Preda", false, AbstractElemFactory.TAXA));
            biblioteca.AdaugaElem(new CarteParamFactory("Dictionar Explicativ", "Academia Romana", true, 0m));
            biblioteca.AdaugaElem(new CarteParamFactory("Manuscris Rara", "Anonim", true, AbstractElemFactory.TAXA));

            biblioteca.AdaugaElem(new RevistaParamFactory("National Geographic", false, 0m));
            biblioteca.AdaugaElem(new RevistaParamFactory("Stiinta si Tehnica", false, AbstractElemFactory.TAXA));
            biblioteca.AdaugaElem(new RevistaParamFactory("Arhiva Veche", true, 0m));
        }
    }
}