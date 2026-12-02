using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaApp
{
    public abstract class AbstractElem : IComparare<string>
    {
        private string id;
        private string titlu;
        private Imprumut imprumutatDe;
        private List<Retinere> retineri = new List<Retinere>();

        protected AbstractElem(string id, string titlu)
        {
            this.id = id;
            this.titlu = titlu;
        }

        public bool Compara(string id) { return this.id == id; }
        public string GetID() { return id; }
        public string GetTitlu() { return titlu; }

        public abstract void Accept(IAbstractElemVisitor viz);
        public abstract string GetTip();

        public bool EsteImprumutat() { return imprumutatDe != null; }
        public bool AreRetineri() { return retineri.Count > 0; }
        public Imprumut GetImprumut() { return imprumutatDe; }
        public void AdaugaImprumut(Imprumut i) { imprumutatDe = i; }
        public void MarcheazaNeimprumutat() { imprumutatDe = null; }

        public bool AdaugaRetinere(Retinere r)
        {
            if (GasesteRetinere(r.GetMembru()) != null) return false;
            retineri.Add(r);
            return true;
        }

        public Retinere GasesteRetinere(Membru m)
        {
            foreach (Retinere r in retineri)
                if (r.GetMembru() == m) return r;
            return null;
        }

        public Retinere GetPrimaRetinereValida()
        {
            foreach (Retinere r in retineri)
                if (r.EsteValida()) return r;
            return null;
        }

        public void StergeRetinere(Retinere r) { retineri.Remove(r); }
    }
}
