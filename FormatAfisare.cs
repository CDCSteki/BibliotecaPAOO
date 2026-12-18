using System;
using System.Collections.Generic;
using System.Globalization;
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

        public void Visit(ElemInSala elem)
        {
            if (elem.GetInSala())
                text.AppendLine("    Acces : doar in sala de lectura");
        }

        public void Visit(ElemCuTaxa elem)
        {
            text.AppendLine("    Taxa  : " + elem.GetTaxa().ToString("0.00", CultureInfo.InvariantCulture) + " lei");
        }

        private string Stare(AbstractElem elem)
        {
            if (!elem.EsteImprumutat()) return "disponibil";

            Imprumut i = elem.GetImprumut();
            if (i.GetInSala()) return "in sala de lectura (indisponibil pana la returnare)";
            return "imprumutat pana la " + i.GetDataLimita().ToString("dd.MM.yyyy");
        }
    }
}
