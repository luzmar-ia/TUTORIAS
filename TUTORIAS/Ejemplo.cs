using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TUTORIAS
{
    internal class Ejemplo
    {
        public string Name { get; set; }
        public void MostrarNombre()
        {
            MessageBox.Show(Name);
        }
        public Ejemplo() 
        {
        
        }    
    }
}
