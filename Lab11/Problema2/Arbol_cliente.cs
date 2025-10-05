using Lab11.Problema1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab11.Problema2
{
    public class Arbol_cliente
    {
        Nodo_cliente raiz;
        long limit;
        long contador;
        public Arbol_cliente(long limit)
        {
            raiz = null;
            this.limit = limit;
            contador = 0;
        }
        private bool Lleno() => contador == limit;
        private bool vacio() => contador == 0;

        #region Forma de insertar
        public void Insertar(Cliente datos)
        {
            if (Lleno()) return;
            raiz = Insertar(raiz, datos);
            contador++;
        }
        private Nodo_cliente Insertar(Nodo_cliente select, Cliente datos)
        {
            if (select == null) return select = new Nodo_cliente(datos);
            else if (select.datos.total > datos.total) select.left = Insertar(select.left, datos);
            else if (select.datos.total < datos.total) select.right = Insertar(select.right, datos);
            return select;
        }
        #endregion

        #region metodos para imprimir
        public void Imprimir(string opcion, DataGridView dataG)
        {
            dataG.Rows.Clear();
            switch (opcion)
            {
                case "PostOrder": PostOrder(raiz, dataG); break;
                case "PreOrder": PreOrder(raiz, dataG); break;
                default: InOrder(raiz, dataG); break;
            }
        }

        private void InOrder(Nodo_cliente nodo, DataGridView dataG)
        {
            if (nodo == null) return;
            InOrder(nodo.left, dataG);
            dataG.Rows.Add(nodo.datos.cliente, nodo.datos.total);
            InOrder(nodo.right, dataG);
        }
        private void PostOrder(Nodo_cliente nodo, DataGridView dataG)
        {
            if (nodo == null) return;
            PostOrder(nodo.left, dataG);
            PostOrder(nodo.right, dataG);
            dataG.Rows.Add(nodo.datos.cliente, nodo.datos.total);
        }
        private void PreOrder(Nodo_cliente nodo, DataGridView dataG)
        {
            if (nodo == null) return;
            dataG.Rows.Add(nodo.datos.cliente, nodo.datos.total);
            PreOrder(nodo.left, dataG);
            PreOrder(nodo.right, dataG);
        }
        #endregion

        #region Formas de eliminar. //Son muchos mrd
        public void Eliminar(decimal precio)
        {
            raiz = eliminar_nodo(raiz, precio);
        }
        private Nodo_cliente eliminar_nodo(Nodo_cliente nodo, decimal precio)
        {
            if (nodo == null) return null;

            if (nodo.datos.total > precio) nodo.left = eliminar_nodo(nodo.left, precio);
            else if (nodo.datos.total < precio) nodo.right = eliminar_nodo(nodo.right, precio);
            else
            {
                // El nodo no tiene hijos
                if (nodo.left == null && nodo.right == null)
                {
                    nodo = null;
                    return nodo;
                }

                //El nodo tiene un solo hijo
                if (nodo.left == null)
                {
                    return nodo.right;
                }
                else if (nodo.right == null)
                {
                    return nodo.left;
                }

                //En caso de tener 2 hijos
                Nodo_cliente remplazar = Minprecio(nodo.right);
                nodo.datos = remplazar.datos;
                nodo.right = eliminar_nodo(nodo.right, remplazar.datos.total);
            }
            return nodo;
        }
        public Nodo_cliente Minprecio(Nodo_cliente nodo)
        {
            if (nodo == null) return null;

            while (nodo.left != null) nodo = nodo.left;
            return nodo;
        }
        #endregion
    }
}
