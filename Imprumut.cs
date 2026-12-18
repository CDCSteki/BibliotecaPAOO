using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaApp
{
    public class Imprumut
    {
        public const int ZileImprumut = 30;
        public const decimal TarifPeZi = 2m;
        public const int ZileSala = 0;
        private bool inSala;

        private DateTime dataImprumut;
        private DateTime dataLimita;
        private Membru membru;
        private AbstractElem elem;

        public Imprumut(Membru membru, AbstractElem elem) : this(membru, elem, false) { }

        public Imprumut(Membru membru, AbstractElem elem, bool inSala)
        {
            this.membru = membru;
            this.elem = elem;
            this.inSala = inSala;
            this.dataImprumut = DateTime.Now;
            this.dataLimita = dataImprumut.AddDays(inSala ? ZileSala : ZileImprumut);
        }
        public DateTime GetDataImprumut() { return dataImprumut; }
        public bool GetInSala() { return inSala; }
        public Membru GetMembru() { return membru; }
        public AbstractElem GetElem() { return elem; }
        public DateTime GetDataLimita() { return dataLimita; }

        public int ZileIntarziere(DateTime dataReturnare)
        {
            int zile = (dataReturnare.Date - dataLimita.Date).Days;
            return zile > 0 ? zile : 0;
        }

        // penalizarea se dubleaza daca elementul are retineri
        public decimal CalculeazaPenalizare(DateTime dataReturnare, bool areRetineri)
        {
            decimal penalizare = ZileIntarziere(dataReturnare) * TarifPeZi;
            return areRetineri ? penalizare * 2 : penalizare;
        }
    }
}
