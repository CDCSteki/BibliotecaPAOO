using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaApp
{
    public class ElemInSala : ElemDecorator
    {
        private bool inSala;

        public ElemInSala (AbstractElem element, bool inSala) : base(element)
        {
            this.inSala = inSala;
        }

        public bool GetInSala() { return inSala; }
        public override void Accept(IAbstractElemVisitor viz)
        {
            Element.Accept(viz);
            viz.Visit(this);
        }
        public override bool EsteInSala() { return inSala || Element.EsteInSala(); }
    }
}
