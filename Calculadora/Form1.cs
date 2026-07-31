using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculadora
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textuser1.Text == "Juan" && textconclave.Text == "54413")
            {
                this.Hide();
                Form2 app = new Form2();
                app.Show();

            }
            else
            {
                MessageBox.Show("sus Datos son invalidos, por favor verifique sus datos e intente nuevamente");
            }
        }
    }
}
