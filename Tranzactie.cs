using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaApp
{
    public class Tranzactie
    {
        private TipTranzactie tip;
        private DateTime data;
        private Membru membru;
        private AbstractElem elem;
        private decimal suma;

        public Tranzactie(TipTranzactie tip, DateTime data, Membru membru, AbstractElem elem)
            : this(tip, data, membru, elem, 0m) { }

        public Tranzactie(TipTranzactie tip, DateTime data, Membru membru, AbstractElem elem, decimal suma)
        {
            this.tip = tip;
            this.data = data;
            this.membru = membru;
            this.elem = elem;
            this.suma = suma;
        }

        public TipTranzactie GetTip() { return tip; }
        public DateTime GetData() { return data; }
        public Membru GetMembru() { return membru; }
        public AbstractElem GetElem() { return elem; }
        public decimal GetSuma() { return suma; }

        public override string ToString()
        {
            string s = $"{data:dd.MM.yyyy HH:mm} | {tip} | membru {membru.GetID()}";
            if (elem != null) s += " | " + elem.GetTip() + " " + elem.GetID();
            if (suma > 0) s += " | " + suma.ToString("0.00", CultureInfo.InvariantCulture) + " lei";
            return s;
        }
    }
}
