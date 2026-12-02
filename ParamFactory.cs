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
        protected ParamFactory(string titlu) { this.titlu = titlu; }
        public string Titlu { get { return titlu; } }
    }
}
