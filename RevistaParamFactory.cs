using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaApp
{
    public class RevistaParamFactory : ParamFactory
    {
        public RevistaParamFactory(string titlu) : base(titlu, false, 0m) { }
        public RevistaParamFactory(string titlu, bool inSala, decimal taxa) : base(titlu, inSala, taxa) { }
    }
}
