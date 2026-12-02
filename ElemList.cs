using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaApp
{
    public class ElemList<T, K> where T : IComparare<K>
    {
        private List<T> elemente = new List<T>();

        public bool Insereaza(T elem)
        {
            elemente.Add(elem);
            return true;
        }

        public T? Cauta(K id)
        {
            foreach (T e in elemente)
                if (e.Compara(id)) return e;
            return default;
        }

        public bool Sterge(T elem)
        {
            return elemente.Remove(elem);
        }

        public List<T> GetToate()
        {
            return new List<T>(elemente);
        }
    }
}
