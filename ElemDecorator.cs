using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaApp
{
    public abstract class ElemDecorator : AbstractElem
    {
        private AbstractElem element;

        protected ElemDecorator(AbstractElem element) : base(element.GetID(), element.GetTitlu())
        {
            this.element = element;
        }

        public AbstractElem Element { get { return element; } }

        public override string GetTip() {  return element.GetTip(); }

        public override bool EsteImprumutat() { return element.EsteImprumutat(); }
        public override bool AreRetineri() { return element.AreRetineri(); }
        public override Imprumut GetImprumut() { return element.GetImprumut(); }
        public override void AdaugaImprumut(Imprumut i) { element.AdaugaImprumut(i); }
        public override void MarcheazaNeimprumutat() { element.MarcheazaNeimprumutat(); }
        public override bool AdaugaRetinere(Retinere r) { return element.AdaugaRetinere(r); }
        public override Retinere GasesteRetinere(Membru m) { return element.GasesteRetinere(m); }
        public override Retinere GetPrimaRetinereValida() { return element.GetPrimaRetinereValida(); }
        public override void StergeRetinere(Retinere r) { element.StergeRetinere(r); }
        public override bool EsteInSala() { return element.EsteInSala(); }
        public override decimal GetTaxaTotala() { return element.GetTaxaTotala(); }
    }
}
