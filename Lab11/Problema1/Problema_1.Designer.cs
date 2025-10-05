namespace Lab11.Problema1
{
    partial class Problema_1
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
            Codigo = new DataGridViewTextBoxColumn();
            Cantidad = new DataGridViewTextBoxColumn();
            Autor = new DataGridViewTextBoxColumn();
            Titulo = new DataGridViewTextBoxColumn();
            toolStrip1 = new ToolStrip();
            ImprimirInOrder = new ToolStripButton();
            ImprimirPostOrder = new ToolStripButton();
            ImprimirPreOrder = new ToolStripButton();
            label1 = new Label();
            CantLibros = new Label();
            ((System.ComponentModel.ISupportInitialize)Tabla).BeginInit();
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // Tabla
            // 
            Tabla.AllowUserToAddRows = false;
            Tabla.AllowUserToDeleteRows = false;
            Tabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Tabla.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Tabla.Columns.AddRange(new DataGridViewColumn[] { Codigo, Cantidad, Autor, Titulo });
            Tabla.Location = new Point(12, 101);
            Tabla.Name = "Tabla";
            Tabla.ReadOnly = true;
            Tabla.RowHeadersVisible = false;
            Tabla.Size = new Size(495, 260);
            Tabla.TabIndex = 0;
            // 
            // Codigo
            // 
            Codigo.HeaderText = "Código";
            Codigo.Name = "Codigo";
            Codigo.ReadOnly = true;
            // 
            // Cantidad
            // 
            Cantidad.HeaderText = "Cantidad";
            Cantidad.Name = "Cantidad";
            Cantidad.ReadOnly = true;
            // 
            // Autor
            // 
            Autor.HeaderText = "Autor";
            Autor.Name = "Autor";
            Autor.ReadOnly = true;
            // 
            // Titulo
            // 
            Titulo.HeaderText = "Título";
            Titulo.Name = "Titulo";
            Titulo.ReadOnly = true;
            // 
            // toolStrip1
            // 
            toolStrip1.Items.AddRange(new ToolStripItem[] { ImprimirInOrder, ImprimirPostOrder, ImprimirPreOrder });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(800, 25);
            toolStrip1.TabIndex = 1;
            toolStrip1.Text = "toolStrip1";
            // 
            // ImprimirInOrder
            // 
            ImprimirInOrder.DisplayStyle = ToolStripItemDisplayStyle.Text;
            ImprimirInOrder.ImageTransparentColor = Color.Magenta;
            ImprimirInOrder.Name = "ImprimirInOrder";
            ImprimirInOrder.Size = new Size(51, 22);
            ImprimirInOrder.Text = "InOrder";
            ImprimirInOrder.TextImageRelation = TextImageRelation.ImageAboveText;
            ImprimirInOrder.Click += ImprimirInOrder_Click;
            // 
            // ImprimirPostOrder
            // 
            ImprimirPostOrder.DisplayStyle = ToolStripItemDisplayStyle.Text;
            ImprimirPostOrder.ImageTransparentColor = Color.Magenta;
            ImprimirPostOrder.Name = "ImprimirPostOrder";
            ImprimirPostOrder.Size = new Size(64, 22);
            ImprimirPostOrder.Text = "PostOrder";
            ImprimirPostOrder.Click += ImprimirPostOrder_Click;
            // 
            // ImprimirPreOrder
            // 
            ImprimirPreOrder.DisplayStyle = ToolStripItemDisplayStyle.Text;
            ImprimirPreOrder.ImageTransparentColor = Color.Magenta;
            ImprimirPreOrder.Name = "ImprimirPreOrder";
            ImprimirPreOrder.Size = new Size(58, 22);
            ImprimirPreOrder.Text = "PreOrder";
            ImprimirPreOrder.Click += ImprimirPreOrder_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(569, 158);
            label1.Name = "label1";
            label1.Size = new Size(58, 15);
            label1.TabIndex = 2;
            label1.Text = "Cantidad:";
            // 
            // CantLibros
            // 
            CantLibros.AutoSize = true;
            CantLibros.Location = new Point(569, 201);
            CantLibros.Name = "CantLibros";
            CantLibros.Size = new Size(58, 15);
            CantLibros.TabIndex = 3;
            CantLibros.Text = "Cantidad:";
            // 
            // Problema_1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(CantLibros);
            Controls.Add(label1);
            Controls.Add(toolStrip1);
            Controls.Add(Tabla);
            Name = "Problema_1";
            Text = "Problema_1";
            ((System.ComponentModel.ISupportInitialize)Tabla).EndInit();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView Tabla;
        private DataGridViewTextBoxColumn Codigo;
        private DataGridViewTextBoxColumn Cantidad;
        private DataGridViewTextBoxColumn Autor;
        private DataGridViewTextBoxColumn Titulo;
        private ToolStrip toolStrip1;
        private ToolStripButton ImprimirInOrder;
        private ToolStripButton ImprimirPostOrder;
        private ToolStripButton ImprimirPreOrder;
        private Label label1;
        private Label CantLibros;
    }
}