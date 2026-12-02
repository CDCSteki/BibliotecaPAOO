using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaApp
{
    public class ListaMembri : ElemList<Membru, string>
    {
        private static ListaMembri singleton;

        private ListaMembri() { }

        public static ListaMembri Instance()
        {
            if (singleton == null) singleton = new ListaMembri();
            return singleton;
        }
    }
}
