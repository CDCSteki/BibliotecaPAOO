using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaApp
{
    public class AbstractElemFactory
    {
        public const string CARTE = "Carte";
        public const string REVISTA = "Revista";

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
            if (pc != null) return new Carte(UrmatorulId(), pc.Titlu, pc.Autor);

            RevistaParamFactory pr = paramf as RevistaParamFactory;
            if (pr != null) return new Revista(UrmatorulId(), pr.Titlu);

            return null;
        }

        // Alegere dupa numele tipului
        public AbstractElem CreazaElemConcret(string tip, string titlu, string autor)
        {
            switch (tip)
            {
                case CARTE: return CreazaElemConcret(new CarteParamFactory(titlu, autor));
                case REVISTA: return CreazaElemConcret(new RevistaParamFactory(titlu));
                default: return null;
            }
        }

        private string UrmatorulId()
        {
            contor++;
            return contor.ToString();
        }
    }
}
