using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaApp
{
    public class Carte : AbstractElem
    {
        private string autor;

        public Carte(string id, string titlu, string autor) : base(id, titlu)
        {
            this.autor = autor;
        }

        public string GetAutor() {  return autor; }
        public override void Accept(IAbstractElemVisitor viz)
        {
            viz.Visit(this);
        }
        public override string GetTip() { return "Carte"; }

    }
}
