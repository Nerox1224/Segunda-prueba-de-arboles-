using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab11.Problema1
{
    public partial class Problema_1 : Form
    {
        Arbol_libros a = new Arbol_libros();
        public Problema_1()
        {
            InitializeComponent();
            a.Insertar(new Libros(158, 6, "Nero", "Aquiles"));
            a.Insertar(new Libros(112, 4, "Alice", "La vuelta al munod en 80 días"));
            a.Insertar(new Libros(18, 5, "Mike", "Muerte anunciada"));
            a.Insertar(new Libros(14, 4, "Akaba", "Matora"));
            a.Insertar(new Libros(188, 1, "Morimoto", "Hishiki no hito"));
            a.Imprimir("InOrder", Tabla);
            CantLibros.Text = a.CantLibros();
        }

        private void ImprimirInOrder_Click(object sender, EventArgs e)
        {
            a.Imprimir("InOrder", Tabla);
        }

        private void ImprimirPostOrder_Click(object sender, EventArgs e)
        {
            a.Imprimir("PostOrder", Tabla);
        }

        private void ImprimirPreOrder_Click(object sender, EventArgs e)
        {
            a.Imprimir("PreOrder", Tabla);
        }
    }
}
