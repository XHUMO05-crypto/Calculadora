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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int N1 = int.Parse (num1.Text);
            int N2 = int.Parse(num2.Text);
            int N3 = int.Parse(num3.Text);
            int suma = N1 + N2 + N3;
            MessageBox.Show("El resultado de la suma es: " + suma);
        }

        private void btnResta_Click(object sender, EventArgs e)
        {
            int N1 = int.Parse(num1.Text);
            int N2 = int.Parse(num2.Text);
            int N3 = int.Parse(num3.Text);
            int resta = N1 - N2 - N3;
            MessageBox.Show("el resultado de la resta es : " + resta);
        }

        private void btnDivision_Click(object sender, EventArgs e)
        {
            float N1 = float.Parse(num1.Text);
            float N2 = float.Parse(num2.Text);
            float N3 = float.Parse(num3.Text);
            
            if (N2 >0 || N3 > 0)
            {

                float division = N1 / N2 / N3;
                MessageBox.Show("El resultado de la división es: " + division);
            }
            else
            {
                MessageBox.Show("No se puede dividir entre cero ");
            }
        }

        private void btnProducto_Click(object sender, EventArgs e)
        {
            int N1 = int.Parse(num1.Text);
            int N2 = int.Parse(num2.Text);
            int N3 = int.Parse(num3.Text);
            int producto = N1 * N2 * N3;
            MessageBox.Show ("el producto de los tres numeros es: " + producto);
        }
    }
}
