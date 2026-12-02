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

        private DateTime dataLimita;
        private Membru membru;
        private AbstractElem elem;

        public Imprumut(Membru membru, AbstractElem elem)
        {
            this.membru = membru;
            this.elem = elem;
            this.dataLimita = DateTime.Now.AddDays(ZileImprumut);
        }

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
