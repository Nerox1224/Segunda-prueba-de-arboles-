using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab11.Problema2
{
    public partial class Problema_2 : Form
    {
        Arbol_cliente cliente = new Arbol_cliente(0);
        public Problema_2()
        {
            InitializeComponent();
        }

        private void txtNumClientes_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true;
        }

        private void txtComida_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.') e.Handled = true;
            if (e.KeyChar == '.' && txtNumClientes.Text.Contains('.')) e.Handled = true;
        }

        private void NumClientes_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNumClientes.Text)) return;
            cliente = new Arbol_cliente(Convert.ToInt64(txtNumClientes.Text));
            txtNumClientes.Clear();
        }

        private void Guardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCliente.Text)) return;
            decimal.TryParse(txtComida?.Text, out decimal p_comida);
            decimal.TryParse(txtBebida?.Text, out decimal p_bebida);
            decimal.TryParse(txtPostre?.Text, out decimal p_postre);
            decimal.TryParse(txtPropina?.Text, out decimal p_propina);
            cliente.Insertar(new Cliente(txtCliente.Text, p_comida, p_bebida, p_postre, p_propina));
            cliente.Imprimir("InOrder",Tabla);
        }

        private void InOrder_Click(object sender, EventArgs e)
        {
            cliente.Imprimir("InOrder", Tabla);
        }

        private void PostOrder_Click(object sender, EventArgs e)
        {
            cliente.Imprimir("PostOrder", Tabla);
        }

        private void PreOrder_Click(object sender, EventArgs e)
        {
            cliente.Imprimir("PreOrder", Tabla);
        }
    }
}
