using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaApp
{
    public class Revista : AbstractElem
    {
        public Revista(string id, string titlu) : base(id, titlu) { }

        public override void Accept(IAbstractElemVisitor viz)
        {
            viz.Visit(this);
        }

        public override string GetTip() { return "Revista"; }
    }
}
