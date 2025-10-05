using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab11.Problema1
{
    public class Nodo_libros
    {
        public Libros datos;
        public string MayMen;
        public Nodo_libros right;
        public Nodo_libros left;
        public Nodo_libros(Libros datos)
        {
            this.datos = datos;
            right = null;
            left = null;
        }
    }
}
