using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab11.Problema1
{
    public class Libros
    {
        public long codigo, stock;
        public string autor, titulo;
        public Libros(long codigo, long stock, string autor, string titulo)
        {
            this.codigo = codigo;
            this.stock = stock;
            this.autor = autor;
            this.titulo = titulo;
        }
    }
}
