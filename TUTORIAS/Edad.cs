using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace TUTORIAS
{
    public partial class Edad : Form
    {
        public Edad()
        {
            InitializeComponent();
        }

        private void btlCalcular_Click(object sender, EventArgs e)
        {
            try
            {
                CalculadoraEdad edad = new CalculadoraEdad
                {
                    anoNacimiento = Convert.ToInt32(textBox1.Text),
                    mesNacimiento = Convert.ToInt32(textBox2.Text),
                    anoActual = Convert.ToInt32(textBox4.Text),
                    mesActual = Convert.ToInt32(textBox3.Text)
                };

                string resultado = edad.CalcularEdad();
                MessageBox.Show(resultado);
            }
            catch
            {
                MessageBox.Show("Error: verifica que los campos solo contengan números válidos.");
            }
        }

        private void Edad_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
