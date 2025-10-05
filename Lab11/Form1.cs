using Lab11.Problema1;
using Lab11.Problema2;

namespace Lab11
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void open_form(Form form)
        {
            form.MdiParent = this;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            form.Show();
        }

        private void ViewProblem1_Click(object sender, EventArgs e)
        {
            open_form(new Problema_1());
        }

        private void Problem2_Click(object sender, EventArgs e)
        {
            open_form(new Problema_2());
        }
    }
}
