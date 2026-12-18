using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaApp
{
    public interface IAbstractElemVisitor
    {
        void Visit(AbstractElem elem);
        void Visit(Carte carte);
        void Visit(Revista revista);
        void Visit(ElemCuTaxa elem);
        void Visit(ElemInSala elem);

    }
}
