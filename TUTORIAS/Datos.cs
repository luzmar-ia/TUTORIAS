using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TUTORIAS
{
    internal class Datos
    {
        public string Nombre { get; set; }
        public string Numero { get; set; }
        
        public Datos()
        {
            Nombre = "Mario";
            Numero = "1234567892";
        }

        public void MostrarDatos()
        {
            MessageBox.Show($"Nombre: {Nombre}, Numero de teléfono: {Numero}");
        }
    }
}
