using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaApp
{
    public class FormatAfisare : IAbstractElemVisitor
    {
        private StringBuilder text = new StringBuilder();

        public string GetText() { return text.ToString(); }

        public void Visit(AbstractElem elem)
        {
            text.AppendLine("[" + elem.GetID() + "] " + elem.GetTip().ToUpper());
            text.AppendLine("    Titlu : " + elem.GetTitlu());
            text.AppendLine("    Stare : " + Stare(elem));
        }

        public void Visit(Carte carte)
        {
            text.AppendLine("[" + carte.GetID() + "] CARTE");
            text.AppendLine("    Titlu : " + carte.GetTitlu());
            text.AppendLine("    Autor : " + carte.GetAutor());
            text.AppendLine("    Stare : " + Stare(carte));
        }

        public void Visit(Revista revista)
        {
            text.AppendLine("[" + revista.GetID() + "] REVISTA");
            text.AppendLine("    Titlu : " + revista.GetTitlu());
            text.AppendLine("    Stare : " + Stare(revista));
        }

        private string Stare(AbstractElem elem)
        {
            if (!elem.EsteImprumutat()) return "disponibil";
            return "imprumutat pana la " + elem.GetImprumut().GetDataLimita().ToString("dd.MM.yyyy");
        }
    }
}
