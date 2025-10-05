using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab11.Problema2
{
    public class Cliente
    {
        public string cliente;
        public decimal comida, bebida, postre, propina;
        public decimal total;
        public Cliente(string cliente,decimal comida,decimal bebida,decimal postre,decimal propina)
        {
            this.cliente = cliente;
            this.comida = comida;
            this.bebida = bebida;
            this.postre = postre;
            this.propina = propina;
            total = comida + bebida + postre + propina;
        }
    }
}
