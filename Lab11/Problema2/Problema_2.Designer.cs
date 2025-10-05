namespace Lab11.Problema2
{
    partial class Problema_2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Tabla = new DataGridView();
            Nombre = new DataGridViewTextBoxColumn();
            Total = new DataGridViewTextBoxColumn();
            txtNumClientes = new TextBox();
            txtCliente = new TextBox();
            txtComida = new TextBox();
            txtBebida = new TextBox();
            txtPostre = new TextBox();
            txtPropina = new TextBox();
            NumClientes = new Button();
            Guardar = new Button();
            InOrder = new Button();
            PostOrder = new Button();
            PreOrder = new Button();
            ((System.ComponentModel.ISupportInitialize)Tabla).BeginInit();
            SuspendLayout();
            // 
            // Tabla
            // 
            Tabla.AllowUserToAddRows = false;
            Tabla.AllowUserToDeleteRows = false;
            Tabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Tabla.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Tabla.Columns.AddRange(new DataGridViewColumn[] { Nombre, Total });
            Tabla.Location = new Point(502, 24);
            Tabla.Name = "Tabla";
            Tabla.ReadOnly = true;
            Tabla.RowHeadersVisible = false;
            Tabla.Size = new Size(273, 396);
            Tabla.TabIndex = 1;
            // 
            // Nombre
            // 
            Nombre.HeaderText = "Nombre";
            Nombre.Name = "Nombre";
            Nombre.ReadOnly = true;
            // 
            // Total
            // 
            Total.HeaderText = "Total a  pagar";
            Total.Name = "Total";
            Total.ReadOnly = true;
            // 
            // txtNumClientes
            // 
            txtNumClientes.Location = new Point(31, 24);
            txtNumClientes.Name = "txtNumClientes";
            txtNumClientes.PlaceholderText = "Cantidad de clientes";
            txtNumClientes.Size = new Size(133, 23);
            txtNumClientes.TabIndex = 2;
            txtNumClientes.KeyPress += txtNumClientes_KeyPress;
            // 
            // txtCliente
            // 
            txtCliente.Location = new Point(31, 86);
            txtCliente.Name = "txtCliente";
            txtCliente.PlaceholderText = "Cliente";
            txtCliente.Size = new Size(133, 23);
            txtCliente.TabIndex = 3;
            // 
            // txtComida
            // 
            txtComida.Location = new Point(31, 115);
            txtComida.Name = "txtComida";
            txtComida.PlaceholderText = "Comida";
            txtComida.Size = new Size(133, 23);
            txtComida.TabIndex = 4;
            txtComida.KeyPress += txtComida_KeyPress;
            // 
            // txtBebida
            // 
            txtBebida.Location = new Point(31, 144);
            txtBebida.Name = "txtBebida";
            txtBebida.PlaceholderText = "Bebida";
            txtBebida.Size = new Size(133, 23);
            txtBebida.TabIndex = 5;
            txtBebida.KeyPress += txtComida_KeyPress;
            // 
            // txtPostre
            // 
            txtPostre.Location = new Point(31, 173);
            txtPostre.Name = "txtPostre";
            txtPostre.PlaceholderText = "Postre";
            txtPostre.Size = new Size(133, 23);
            txtPostre.TabIndex = 6;
            txtPostre.KeyPress += txtComida_KeyPress;
            // 
            // txtPropina
            // 
            txtPropina.Location = new Point(31, 202);
            txtPropina.Name = "txtPropina";
            txtPropina.PlaceholderText = "Propina";
            txtPropina.Size = new Size(133, 23);
            txtPropina.TabIndex = 7;
            txtPropina.KeyPress += txtComida_KeyPress;
            // 
            // NumClientes
            // 
            NumClientes.Location = new Point(204, 24);
            NumClientes.Name = "NumClientes";
            NumClientes.Size = new Size(148, 33);
            NumClientes.TabIndex = 8;
            NumClientes.Text = "Agregar clientes";
            NumClientes.UseVisualStyleBackColor = true;
            NumClientes.Click += NumClientes_Click;
            // 
            // Guardar
            // 
            Guardar.Location = new Point(204, 134);
            Guardar.Name = "Guardar";
            Guardar.Size = new Size(148, 33);
            Guardar.TabIndex = 9;
            Guardar.Text = "Guardar";
            Guardar.UseVisualStyleBackColor = true;
            Guardar.Click += Guardar_Click;
            // 
            // InOrder
            // 
            InOrder.Location = new Point(48, 302);
            InOrder.Name = "InOrder";
            InOrder.Size = new Size(148, 33);
            InOrder.TabIndex = 10;
            InOrder.Text = "InOrder";
            InOrder.UseVisualStyleBackColor = true;
            InOrder.Click += InOrder_Click;
            // 
            // PostOrder
            // 
            PostOrder.Location = new Point(48, 341);
            PostOrder.Name = "PostOrder";
            PostOrder.Size = new Size(148, 33);
            PostOrder.TabIndex = 11;
            PostOrder.Text = "PostOrder";
            PostOrder.UseVisualStyleBackColor = true;
            PostOrder.Click += PostOrder_Click;
            // 
            // PreOrder
            // 
            PreOrder.Location = new Point(48, 380);
            PreOrder.Name = "PreOrder";
            PreOrder.Size = new Size(148, 33);
            PreOrder.TabIndex = 12;
            PreOrder.Text = "PreOrder";
            PreOrder.UseVisualStyleBackColor = true;
            PreOrder.Click += PreOrder_Click;
            // 
            // Problema_2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(PreOrder);
            Controls.Add(PostOrder);
            Controls.Add(InOrder);
            Controls.Add(Guardar);
            Controls.Add(NumClientes);
            Controls.Add(txtPropina);
            Controls.Add(txtPostre);
            Controls.Add(txtBebida);
            Controls.Add(txtComida);
            Controls.Add(txtCliente);
            Controls.Add(txtNumClientes);
            Controls.Add(Tabla);
            Name = "Problema_2";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)Tabla).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView Tabla;
        private DataGridViewTextBoxColumn Nombre;
        private DataGridViewTextBoxColumn Total;
        private TextBox txtNumClientes;
        private TextBox txtCliente;
        private TextBox txtComida;
        private TextBox txtBebida;
        private TextBox txtPostre;
        private TextBox txtPropina;
        private Button NumClientes;
        private Button Guardar;
        private Button InOrder;
        private Button PostOrder;
        private Button PreOrder;
    }
}