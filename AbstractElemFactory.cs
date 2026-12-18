using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaApp
{
    public class AbstractElemFactory
    {
        public const decimal TAXA = 5m; //taxa fixa

        private static AbstractElemFactory singleton;
        private int contor = 0;

        private AbstractElemFactory() { }

        public static AbstractElemFactory Instance()
        {
            if (singleton == null) singleton = new AbstractElemFactory();
            return singleton;
        }

        // tipul concret se alege dupa tipul parametrului primit
        public AbstractElem CreazaElemConcret(ParamFactory paramf)
        {
            CarteParamFactory pc = paramf as CarteParamFactory;

            RevistaParamFactory pr = paramf as RevistaParamFactory;

            AbstractElem elem;
            if (pc != null) elem = new Carte(UrmatorulId(), pc.Titlu, pc.Autor);
            else if (pr != null) elem = new Revista(UrmatorulId(), pr.Titlu);
            else return null;

            if (paramf.InSala) elem = new ElemInSala(elem, true);
            if (paramf.Taxa > 0) elem = new ElemCuTaxa(elem, paramf.Taxa);
            return elem;


        }

        private string UrmatorulId()
        {
            contor++;
            return contor.ToString();
        }
    }
}
