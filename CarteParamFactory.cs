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
        public CarteParamFactory(string titlu, string autor) : this(titlu, autor, false, 0m) { }
        public CarteParamFactory(string titlu, string autor, bool inSala, decimal taxa) : base(titlu, inSala, taxa)
        {
            this.autor = autor;
        }
        public string Autor { get { return autor; } }
    }
}
