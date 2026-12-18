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
        public const int ZileRezervare = 3;

        private Membru rezervatPentru;
        private DateTime? rezervareExpiraLa;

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

        public virtual bool EsteImprumutat() { return imprumutatDe != null; }
        public virtual bool AreRetineri() { return retineri.Exists(r => r.EsteValida()); }
        public virtual Imprumut GetImprumut() { return imprumutatDe; }
        public virtual void AdaugaImprumut(Imprumut i) { imprumutatDe = i; }
        public virtual void MarcheazaNeimprumutat() { imprumutatDe = null; }
        public virtual bool EsteInSala() { return false; }
        public virtual decimal GetTaxaTotala() { return 0m; }
        public virtual Membru GetRezervatPentru() { return rezervatPentru; }
        public virtual DateTime? GetRezervareExpiraLa() { return rezervareExpiraLa; }

        public virtual bool AdaugaRetinere(Retinere r)
        {
            retineri.RemoveAll(x => !x.EsteValida());
            if (GasesteRetinere(r.GetMembru()) != null) return false;
            retineri.Add(r);
            return true;
        }

        public virtual Retinere GasesteRetinere(Membru m)
        {
            foreach (Retinere r in retineri)
                if (r.GetMembru() == m) return r;
            return null;
        }

        public virtual Retinere GetPrimaRetinereValida()
        {
            foreach (Retinere r in retineri)
                if (r.EsteValida()) return r;
            return null;
        }

        public virtual void StergeRetinere(Retinere r) { retineri.Remove(r); }

        public virtual bool EsteRezervatValid()
        {
            return rezervatPentru != null && rezervareExpiraLa.HasValue && DateTime.Now <= rezervareExpiraLa.Value;
        }

        public virtual void RezervaPentru(Membru m)
        {
            rezervatPentru = m;
            rezervareExpiraLa = DateTime.Now.AddDays(ZileRezervare);
        }

        public virtual void ElibereazaRezervare()
        {
            rezervatPentru = null;
            rezervareExpiraLa = null;
        }

        public virtual void CurataRetineriExpirate()
        {
            retineri.RemoveAll(x => !x.EsteValida());
        }
    }
}
