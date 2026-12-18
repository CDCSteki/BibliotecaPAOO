using System;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaApp
{
    public class Membru : IComparare<string>
    {
        private static int contor = 0;

        private string id;
        private string nume;
        private string nrTelefon;
        private string adresa;
        private decimal penalizare = 0m;
        private List<Imprumut> imprumuturi = new List<Imprumut>();
        private List<string> notificari = new List<string>();

        public Membru(string nume, string adresa, string telefon)
        {
            contor++;
            this.id = contor.ToString();
            this.nume = nume;
            this.adresa = adresa;
            this.nrTelefon = telefon;
        }

        public bool Compara(string id) { return this.id == id; }
        public string GetID() { return id; }
        public string GetNume() { return nume; }
        public string GetAdresa() { return adresa; }
        public string GetNrTelefon() { return nrTelefon; }
        public void AdaugaImprumut(Imprumut imprumut) { imprumuturi.Add(imprumut); }

        public void Returneaza(AbstractElem elem)
        {
            imprumuturi.RemoveAll(i => i.GetElem() == elem);
        }

        public List<Imprumut> GetImprumuturi() { return new List<Imprumut>(imprumuturi); }

        public void NotificaDisponibilitate(AbstractElem elem)
        {
            string mesaj = elem.GetTip() + " '" + elem.GetTitlu() + "' (ID " + elem.GetID() + ") este disponibil(a).";

            decimal taxa = elem.GetTaxaTotala();
            if (taxa > 0)
                mesaj += " Taxa de imprumut: " + taxa.ToString("0.00", CultureInfo.InvariantCulture) + " lei.";

            notificari.Add(mesaj);
        }

        public List<string> GetNotificari() { return new List<string>(notificari); }

        public decimal GetPenalizare() { return penalizare; }
        public void AdaugaPenalizare(decimal suma) { penalizare += suma; }
        public void PlatestePenalizare(decimal suma) { penalizare -= suma; }
    }
}
