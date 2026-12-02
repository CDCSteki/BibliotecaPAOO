using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaApp
{
    public class Tranzactii
    {
        private static Tranzactii singleton;
        private List<Tranzactie> lista = new List<Tranzactie>();

        private Tranzactii() { }

        public static Tranzactii Instance()
        {
            if (singleton == null) singleton = new Tranzactii();
            return singleton;
        }

        public bool AdaugaTranzactie(Tranzactie t)
        {
            lista.Add(t);
            return true;
        }

        public List<Tranzactie> GetTranzactii(string idMembru)
        {
            List<Tranzactie> rezultat = new List<Tranzactie>();
            foreach (Tranzactie t in lista)
                if (t.GetMembru().Compara(idMembru)) rezultat.Add(t);
            return rezultat;
        }

        public List<Tranzactie> GetToate()
        {
            return new List<Tranzactie>(lista);
        }
    }
}
