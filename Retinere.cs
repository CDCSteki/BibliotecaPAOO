using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaApp
{
    public class Retinere
    {
        private DateTime dataLimita;
        private Membru membru;
        private AbstractElem elem;

        public Retinere(Membru membru, AbstractElem elem, int nrZile)
        {
            this.membru = membru;
            this.elem = elem;
            this.dataLimita = DateTime.Now.AddDays(nrZile);
        }

        public Membru GetMembru() { return membru; }
        public AbstractElem GetElem() { return elem; }
        public bool EsteValida() { return DateTime.Now <= dataLimita; }
    }
}
