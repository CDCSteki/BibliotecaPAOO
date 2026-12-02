using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaApp
{
    public class CarteParamFactory : ParamFactory
    {
        private string autor;
        public CarteParamFactory(string titlu, string autor) : base(titlu)
        {
            this.autor = autor;
        }
        public string Autor { get { return autor; } }
    }
}
