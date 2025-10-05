using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab11.Problema2
{
    public class Nodo_cliente
    {
        public Cliente datos;
        public Nodo_cliente left, right;
        public Nodo_cliente(Cliente datos)
        {
            this.datos = datos;
            left = null;
            right = null;
        }
    }
}
