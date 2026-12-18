using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaApp
{
    public class Rezultat
    {
        private CodRezultat cod;

        public Rezultat(CodRezultat cod) { this.cod = cod; }

        public CodRezultat Cod { get { return cod; } }
        public bool Succes { get { return cod == CodRezultat.Succes; } }

        public string Mesaj
        {
            get
            {
                switch (cod)
                {
                    case CodRezultat.Succes: return "Operatia s-a finalizat cu succes.";
                    case CodRezultat.DateInvalide: return "Datele introduse nu sunt valide.";
                    case CodRezultat.TipNecunoscut: return "Tipul de element nu este cunoscut.";
                    case CodRezultat.MembruNegasit: return "Membrul nu exista.";
                    case CodRezultat.ElemNegasit: return "Elementul nu exista.";
                    case CodRezultat.ElemDejaImprumutat: return "Elementul este deja imprumutat.";
                    case CodRezultat.ElemNeimprumutat: return "Elementul nu este imprumutat.";
                    case CodRezultat.ElemImprumutat: return "Elementul este imprumutat, nu poate fi eliminat.";
                    case CodRezultat.ElemAreRetineri: return "Elementul are retineri, nu poate fi eliminat.";
                    case CodRezultat.RetinereExistenta: return "Membrul are deja o retinere pe acest element.";
                    case CodRezultat.RetinereInexistenta: return "Membrul nu are nicio retinere pe acest element.";
                    case CodRezultat.ElemRezervatAltMembru: return "Elementul este rezervat pentru un alt membru.";
                    case CodRezultat.FaraPenalizare: return "Membrul nu are penalizari de platit.";
                    case CodRezultat.SumaInvalida: return "Suma trebuie sa fie pozitiva.";
                    case CodRezultat.SumaPreaMare: return "Suma depaseste penalizarea datorata.";
                    case CodRezultat.ElemDoarInSala: return "Elementul poate fi citit doar in sala de lectura si nu se poate imprumuta.";
                    case CodRezultat.TaxaNeplatita: return "Elementul are taxa de imprumut, care trebuie platita inainte de imprumut.";
                    case CodRezultat.RetinereInterzisa: return "Pentru elementele disponibile doar in sala de lectura nu se pot plasa retineri.";
                    case CodRezultat.ElemImprumutatDeMembru: return "Membrul are deja acest element imprumutat, nu poate plasa retinere pe el.";
                    case CodRezultat.DataReturnareInvalida: return "Data returnarii nu poate fi anterioara datei imprumutului.";
                    default: return "Operatie necunoscuta.";
                }
            }
        }
    }

    public class Rezultat<T> : Rezultat
    {
        private T valoare;

        public Rezultat(CodRezultat cod) : base(cod) { }
        public Rezultat(CodRezultat cod, T valoare) : base(cod) { this.valoare = valoare; }

        public T Valoare { get { return valoare; } }
    }

    public class RezultatReturnare : Rezultat
    {
        public RezultatReturnare(CodRezultat cod) : base(cod) { }

        public int ZileIntarziere { get; set; }
        public decimal Penalizare { get; set; }
        public bool PenalizareDublata { get; set; }
        public Membru MembruNotificat { get; set; }

        public bool ArePenalizare { get { return Penalizare > 0; } }
    }
    public class RezultatImprumut : Rezultat<Imprumut>
    {
        public RezultatImprumut(CodRezultat cod) : base(cod) { }
        public RezultatImprumut(CodRezultat cod, Imprumut imprumut) : base(cod, imprumut) { }

        public decimal Taxa { get; set; }       // taxa datorata sau incasata
    }
}
