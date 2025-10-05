using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab11.Problema1
{
    public class Arbol_libros
    {
        Nodo_libros raiz;
        public Arbol_libros() => raiz = null;

        #region Forma de insertar
        public void Insertar(Libros datos) => raiz = Insertar(raiz, datos);
        private Nodo_libros Insertar(Nodo_libros select, Libros datos)
        {
            if (select == null) return select = new Nodo_libros(datos);
            else if (select.datos.codigo > datos.codigo) select.left = Insertar(select.left, datos);
            else if (select.datos.codigo < datos.codigo) select.right = Insertar(select.right, datos);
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

        private void InOrder(Nodo_libros nodo, DataGridView dataG)
        {
            if (nodo == null) return;
            InOrder(nodo.left, dataG);
            dataG.Rows.Add(nodo.datos.codigo, nodo.datos.stock, nodo.datos.autor, nodo.datos.titulo);
            InOrder(nodo.right, dataG);
        }
        private void PostOrder(Nodo_libros nodo, DataGridView dataG)
        {
            if (nodo == null) return;
            PostOrder(nodo.left, dataG);
            PostOrder(nodo.right, dataG);
            dataG.Rows.Add(nodo.datos.codigo, nodo.datos.stock, nodo.datos.autor, nodo.datos.titulo);
        }
        private void PreOrder(Nodo_libros nodo, DataGridView dataG)
        {
            if (nodo == null) return;
            dataG.Rows.Add(nodo.datos.codigo, nodo.datos.stock, nodo.datos.autor, nodo.datos.titulo);
            PreOrder(nodo.left, dataG);
            PreOrder(nodo.right, dataG);
        }
        #endregion

        public string CantLibros()
        {
            return CantLibros(raiz).ToString();
        }
        public long CantLibros(Nodo_libros count)
        {
            if (count == null) return 0;
            return count.datos.stock + CantLibros(count.left) + CantLibros(count.right);
        }
    }
}
