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

        public Retinere(Membru membru, int nrZile)
        {
            this.membru = membru;
            this.dataLimita = DateTime.Now.AddDays(nrZile);
        }

        public Membru GetMembru() { return membru; }
        public bool EsteValida() { return DateTime.Now <= dataLimita; }
    }
}
