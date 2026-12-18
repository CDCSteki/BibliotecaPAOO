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
        public const string CARTE_SALA = "Carte_sala";
        public const string CARTE_TAXA = "Carte_taxa";
        public const string CARTE_SALA_TAXA = "Carte_sala_taxa";
        public const string REVISTA = "Revista";
        public const string REVISTA_SALA = "Revista_sala";
        public const string REVISTA_TAXA = "Revista_taxa";
        public const string REVISTA_SALA_TAXA = "Revista_sala_taxa";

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

        // Alegere dupa numele tipului
        public AbstractElem CreazaElemConcret(string tip, string titlu, string autor)
        {
            switch (tip)
            {
                case CARTE: return CreazaElemConcret(new CarteParamFactory(titlu, autor));
                case CARTE_SALA: return CreazaElemConcret(new CarteParamFactory(titlu, autor, true, 0m));
                case CARTE_TAXA: return CreazaElemConcret(new CarteParamFactory(titlu, autor, false, TAXA));
                case CARTE_SALA_TAXA: return CreazaElemConcret(new CarteParamFactory(titlu, autor, true, TAXA));
                case REVISTA: return CreazaElemConcret(new RevistaParamFactory(titlu));
                case REVISTA_SALA: return CreazaElemConcret(new RevistaParamFactory(titlu, true, 0m));
                case REVISTA_TAXA: return CreazaElemConcret(new RevistaParamFactory(titlu, false, TAXA));
                case REVISTA_SALA_TAXA: return CreazaElemConcret(new RevistaParamFactory(titlu, true, TAXA));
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
