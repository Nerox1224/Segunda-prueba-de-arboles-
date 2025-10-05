namespace Lab11
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            toolStrip1 = new ToolStrip();
            ViewProblem1 = new ToolStripButton();
            Problem2 = new ToolStripButton();
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // toolStrip1
            // 
            toolStrip1.Items.AddRange(new ToolStripItem[] { ViewProblem1, Problem2 });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(800, 25);
            toolStrip1.TabIndex = 1;
            toolStrip1.Text = "toolStrip1";
            // 
            // ViewProblem1
            // 
            ViewProblem1.DisplayStyle = ToolStripItemDisplayStyle.Text;
            ViewProblem1.Image = (Image)resources.GetObject("ViewProblem1.Image");
            ViewProblem1.ImageTransparentColor = Color.Magenta;
            ViewProblem1.Name = "ViewProblem1";
            ViewProblem1.Size = new Size(62, 22);
            ViewProblem1.Text = "Problem1";
            ViewProblem1.Click += ViewProblem1_Click;
            // 
            // Problem2
            // 
            Problem2.DisplayStyle = ToolStripItemDisplayStyle.Text;
            Problem2.Image = (Image)resources.GetObject("Problem2.Image");
            Problem2.ImageTransparentColor = Color.Magenta;
            Problem2.Name = "Problem2";
            Problem2.Size = new Size(71, 22);
            Problem2.Text = "Problema 2";
            Problem2.Click += Problem2_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(toolStrip1);
            IsMdiContainer = true;
            Name = "Form1";
            Text = "Form1";
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolStrip toolStrip1;
        private ToolStripButton ViewProblem1;
        private ToolStripButton Problem2;
    }
}
