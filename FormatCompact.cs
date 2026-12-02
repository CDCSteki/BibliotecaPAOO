using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaApp
{
    public class FormatCompact : IAbstractElemVisitor
    {
        private StringBuilder text = new StringBuilder();

        public string GetText() { return text.ToString(); }

        public void Visit(AbstractElem elem) { Linie(elem, ""); }
        public void Visit(Carte carte) { Linie(carte, " - " + carte.GetAutor()); }
        public void Visit(Revista revista) { Linie(revista, ""); }

        private void Linie(AbstractElem elem, string extra)
        {
            string stare = elem.EsteImprumutat() ? "imprumutat" : "disponibil";
            text.AppendLine(elem.GetID() + " | " + elem.GetTip() + " | " + elem.GetTitlu() + extra + " | " + stare);
        }
    }
}
