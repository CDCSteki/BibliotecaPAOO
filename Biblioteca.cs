using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaApp
{
    public class Biblioteca
    {
        private static Biblioteca singleton;

        private Catalog catalog = Catalog.Instance();
        private ListaMembri membri = ListaMembri.Instance();
        private Tranzactii tranzactii = Tranzactii.Instance();

        private Biblioteca() { }

        public static Biblioteca Instance()
        {
            if (singleton == null) singleton = new Biblioteca();
            return singleton;
        }

        // ---------- membri ----------

        public Rezultat<Membru> AdaugaMembru(string nume, string adresa, string telefon)
        {
            if (string.IsNullOrWhiteSpace(nume))
                return new Rezultat<Membru>(CodRezultat.DateInvalide);

            Membru m = new Membru(nume, adresa, telefon);
            membri.Insereaza(m);
            return new Rezultat<Membru>(CodRezultat.Succes, m);
        }

        public Membru CautaMembru(string idMembru) { return membri.Cauta(idMembru); }
        public List<Membru> GetMembri() { return membri.GetToate(); }

        // ---------- elemente (carti, reviste, ...) ----------

        public Rezultat<AbstractElem> AdaugaElem(ParamFactory paramf)
        {
            if (paramf == null || string.IsNullOrWhiteSpace(paramf.Titlu))
                return new Rezultat<AbstractElem>(CodRezultat.DateInvalide);

            AbstractElem e = AbstractElemFactory.Instance().CreazaElemConcret(paramf);
            if (e == null)
                return new Rezultat<AbstractElem>(CodRezultat.TipNecunoscut);

            catalog.Insereaza(e);
            return new Rezultat<AbstractElem>(CodRezultat.Succes, e);
        }

        public AbstractElem CautaElem(string idElem) { return catalog.Cauta(idElem); }

        // Se elimina doar daca nu e imprumutat si nu are retineri
        public Rezultat EliminaElem(string idElem)
        {
            AbstractElem e = catalog.Cauta(idElem);
            if (e == null) return new Rezultat(CodRezultat.ElemNegasit);
            if (e.EsteImprumutat()) return new Rezultat(CodRezultat.ElemImprumutat);
            if (e.AreRetineri()) return new Rezultat(CodRezultat.ElemAreRetineri);
            ActualizeazaRezervare(e);
            if (e.EsteRezervatValid()) return new Rezultat(CodRezultat.ElemAreRetineri);

            catalog.Sterge(e);
            return new Rezultat(CodRezultat.Succes);
        }

        public int ParcurgeCatalog(IAbstractElemVisitor viz)
        {
            List<AbstractElem> elemente = catalog.GetToate();
            foreach (AbstractElem e in elemente)
                e.Accept(viz);
            return elemente.Count;
        }

        // ---------- imprumut / returnare ----------

        public RezultatImprumut ImprumutaElem(string idElem, string idMembru, bool citireInSala, bool taxaPlatita)
        {
            Membru m = membri.Cauta(idMembru);
            if (m == null) return new RezultatImprumut(CodRezultat.MembruNegasit);

            AbstractElem e = catalog.Cauta(idElem);
            if (e == null) return new RezultatImprumut(CodRezultat.ElemNegasit);
            if (e.EsteImprumutat()) return new RezultatImprumut(CodRezultat.ElemDejaImprumutat);
            ActualizeazaRezervare(e);
            if (e.EsteRezervatValid() && e.GetRezervatPentru() != m)
                return new RezultatImprumut(CodRezultat.ElemRezervatAltMembru);

            // elementul din sala nu se imprumuta acasa: citirea in sala trebuie confirmata
            bool inSala = e.EsteInSala();
            if (inSala && !citireInSala) return new RezultatImprumut(CodRezultat.ElemDoarInSala);

            decimal taxa = e.GetTaxaTotala();
            if (taxa > 0 && !taxaPlatita)
            {
                RezultatImprumut cuTaxa = new RezultatImprumut(CodRezultat.TaxaNeplatita);
                cuTaxa.Taxa = taxa;
                return cuTaxa;
            }

            Imprumut i = new Imprumut(m, e, inSala);
            e.AdaugaImprumut(i);
            if (e.GetRezervatPentru() == m)
                e.ElibereazaRezervare();
            m.AdaugaImprumut(i);
            InregistreazaTranzactie(inSala ? TipTranzactie.CitireInSala : TipTranzactie.Imprumut, m, e, 0m);
            if (taxa > 0) InregistreazaTranzactie(TipTranzactie.PlataTaxa, m, e, taxa);

            RezultatImprumut rez = new RezultatImprumut(CodRezultat.Succes, i);
            rez.Taxa = taxa;
            return rez;
        }

        public RezultatReturnare ReturneazaElem(string idElem, DateTime dataReturnare)
        {
            AbstractElem e = catalog.Cauta(idElem);
            if (e == null) return new RezultatReturnare(CodRezultat.ElemNegasit);
            if (!e.EsteImprumutat()) return new RezultatReturnare(CodRezultat.ElemNeimprumutat);

            Imprumut imprumut = e.GetImprumut();
            if (dataReturnare.Date < imprumut.GetDataImprumut().Date)
                return new RezultatReturnare(CodRezultat.DataReturnareInvalida);
            Membru m = imprumut.GetMembru();
            bool areRetineri = e.AreRetineri();

            RezultatReturnare rez = new RezultatReturnare(CodRezultat.Succes);
            rez.ZileIntarziere = imprumut.ZileIntarziere(dataReturnare);
            rez.Penalizare = imprumut.CalculeazaPenalizare(dataReturnare, areRetineri);
            rez.PenalizareDublata = rez.ArePenalizare && areRetineri;

            m.Returneaza(e);
            e.MarcheazaNeimprumutat();
            InregistreazaTranzactie(TipTranzactie.Retur, m, e, 0m);

            if (rez.ArePenalizare)
            {
                m.AdaugaPenalizare(rez.Penalizare);
                InregistreazaTranzactie(TipTranzactie.Penalizare, m, e, rez.Penalizare);
            }

            rez.MembruNotificat = ProceseazaRetineri(e);
            return rez;
        }

        // ---------- retineri ----------

        // Retinerile se pun doar pe elemente imprumutate
        public Rezultat<Retinere> PlaseazaRetinere(string idMembru, string idElem, int nrZile)
        {
            if (nrZile <= 0) return new Rezultat<Retinere>(CodRezultat.DateInvalide);

            Rezultat verificare = VerificaRetinere(idMembru, idElem);
            if (!verificare.Succes) return new Rezultat<Retinere>(verificare.Cod);

            Membru m = membri.Cauta(idMembru);
            AbstractElem e = catalog.Cauta(idElem);

            Retinere r = new Retinere(m, nrZile);
            if (!e.AdaugaRetinere(r)) return new Rezultat<Retinere>(CodRezultat.RetinereExistenta);

            InregistreazaTranzactie(TipTranzactie.PlasareRetinere, m, e, 0m);
            return new Rezultat<Retinere>(CodRezultat.Succes, r);
        }

        public Rezultat AnuleazaRetinere(string idElem, string idMembru)
        {
            Membru m = membri.Cauta(idMembru);
            if (m == null) return new Rezultat(CodRezultat.MembruNegasit);

            AbstractElem e = catalog.Cauta(idElem);
            if (e == null) return new Rezultat(CodRezultat.ElemNegasit);

            ActualizeazaRezervare(e);
            e.CurataRetineriExpirate();

            if (e.EsteRezervatValid() && e.GetRezervatPentru() == m)
            {
                e.ElibereazaRezervare();
                InregistreazaTranzactie(TipTranzactie.AnulareRetinere, m, e, 0m);
                ProceseazaRetineri(e);
                return new Rezultat(CodRezultat.Succes);
            }

            Retinere r = e.GasesteRetinere(m);
            if (r == null) return new Rezultat(CodRezultat.RetinereInexistenta);

            e.StergeRetinere(r);
            InregistreazaTranzactie(TipTranzactie.AnulareRetinere, m, e, 0m);
            return new Rezultat(CodRezultat.Succes);
        }

        // Primul membru valid din lista este notificat; returneaza membrul sau null
        public Membru ProceseazaRetineri(AbstractElem e)
        {
            e.CurataRetineriExpirate();
            Retinere r = e.GetPrimaRetinereValida();
            if (r == null) return null;

            Membru m = r.GetMembru();
            m.NotificaDisponibilitate(e);
            e.StergeRetinere(r);
            e.RezervaPentru(m);
            InregistreazaTranzactie(TipTranzactie.NotificareRetinere, m, e, 0m);
            return m;
        }

        public Rezultat VerificaRetinere(string idMembru, string idElem)
        {
            Membru m = membri.Cauta(idMembru);
            if (m == null) return new Rezultat(CodRezultat.MembruNegasit);

            AbstractElem e = catalog.Cauta(idElem);
            if (e == null) return new Rezultat(CodRezultat.ElemNegasit);
            if (e.EsteInSala()) return new Rezultat(CodRezultat.RetinereInterzisa);
            if (!e.EsteImprumutat()) return new Rezultat(CodRezultat.ElemNeimprumutat);
            if (e.GetImprumut().GetMembru() == m)
                return new Rezultat(CodRezultat.ElemImprumutatDeMembru);
            if (e.GasesteRetinere(m) != null && e.GasesteRetinere(m).EsteValida())
                return new Rezultat(CodRezultat.RetinereExistenta);

            return new Rezultat(CodRezultat.Succes);
        }

        private void ActualizeazaRezervare(AbstractElem e)
        {
            if (e.GetRezervatPentru() != null && !e.EsteRezervatValid())
            {
                e.ElibereazaRezervare();
                ProceseazaRetineri(e);
            }
        }

        // ---------- penalizari ----------

        public Rezultat PlatestePenalizare(string idMembru, decimal suma)
        {
            Membru m = membri.Cauta(idMembru);
            if (m == null) return new Rezultat(CodRezultat.MembruNegasit);
            if (m.GetPenalizare() <= 0) return new Rezultat(CodRezultat.FaraPenalizare);
            if (suma <= 0) return new Rezultat(CodRezultat.SumaInvalida);
            if (suma > m.GetPenalizare()) return new Rezultat(CodRezultat.SumaPreaMare);

            m.PlatestePenalizare(suma);
            tranzactii.AdaugaTranzactie(new Tranzactie(TipTranzactie.PlataPenalizare, DateTime.Now, m, null, suma));
            return new Rezultat(CodRezultat.Succes);
        }

        // ---------- tranzactii ----------

        public List<Tranzactie> GetTranzactii(string idMembru)
        {
            if (membri.Cauta(idMembru) == null) return null;
            return tranzactii.GetTranzactii(idMembru);
        }

        public List<Tranzactie> GetToateTranzactiile() { return tranzactii.GetToate(); }

        private void InregistreazaTranzactie(TipTranzactie tip, Membru m, AbstractElem e, decimal suma)
        {
            tranzactii.AdaugaTranzactie(new Tranzactie(tip, DateTime.Now, m, e, suma));
        }

        // ---------- helper ----------

        public string FormateazaElem(string idElem, IAbstractElemVisitor viz)
        {
            AbstractElem e = catalog.Cauta(idElem);
            if (e == null) return null;
            e.Accept(viz);
            return viz is FormatAfisare fa ? fa.GetText()
                 : (viz is FormatCompact fc ? fc.GetText() : "");
        }
    }
}
