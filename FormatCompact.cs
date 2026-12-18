using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;

namespace BibliotecaApp
{
    public class FormatCompact : IAbstractElemVisitor
    {
        private StringBuilder text = new StringBuilder();
        private string linie = null;

        public string GetText()
        {
            Inchide();
            return text.ToString();
        }

        public void Visit(AbstractElem elem) { Incepe(elem, ""); }
        public void Visit(Carte carte) { Incepe(carte, " - " + carte.GetAutor()); }
        public void Visit(Revista revista) { Incepe(revista, ""); }

        public void Visit(ElemInSala elem)
        {
            if (elem.GetInSala()) linie += " | doar sala";
        }

        public void Visit(ElemCuTaxa elem)
        {
            linie += " | taxa " + elem.GetTaxa().ToString("0.00", CultureInfo.InvariantCulture) + " lei";
        }

        private void Incepe(AbstractElem elem, string extra)
        {
            Inchide();
            string stare = !elem.EsteImprumutat() ? "disponibil"
             : (elem.GetImprumut().GetInSala() ? "in sala" : "imprumutat");
            linie = elem.GetID() + " | " + elem.GetTip() + " | " + elem.GetTitlu() + extra + " | " + stare;
        }

        private void Inchide()
        {
            if (linie != null)
            {
                text.AppendLine(linie);
                linie = null;
            }
        }
    }
}
