using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TUTORIAS
{
    public partial class Miniagenda : Form
    {
        public Miniagenda()
        {
            InitializeComponent();
        }

        private void Miniagenda_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Datos dat = new Datos();
            dat.Nombre = string.IsNullOrWhiteSpace(textBox1.Text) ? dat.Nombre : textBox1.Text;
            dat.Numero = string.IsNullOrWhiteSpace(textBox2.Text) ? dat.Numero : textBox2.Text;
            dat.MostrarDatos();
        }
    }
}
