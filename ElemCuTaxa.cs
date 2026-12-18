using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaApp
{
    public class ElemCuTaxa : ElemDecorator
    {
        private decimal taxa;
        public ElemCuTaxa(AbstractElem element, decimal taxa) : base(element)
        {
            this.taxa = taxa;
        }
        public decimal GetTaxa() { return taxa; }
        public override void Accept(IAbstractElemVisitor viz)
        {
            Element.Accept(viz);
            viz.Visit(this);
        }
        public override decimal GetTaxaTotala() { return taxa + Element.GetTaxaTotala(); }

    }
}
