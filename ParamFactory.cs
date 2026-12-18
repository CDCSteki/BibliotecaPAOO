using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaApp
{
    public abstract class ParamFactory
    {
        private string titlu;
        private bool inSala;
        private decimal taxa;
        protected ParamFactory(string titlu, bool inSala, decimal taxa)
        {
            this.titlu = titlu;
            this.inSala = inSala;
            this.taxa = taxa;
        }
        public string Titlu { get { return titlu; } }
        public bool InSala { get { return inSala; } }
        public decimal Taxa { get { return taxa; } }
    }
}
