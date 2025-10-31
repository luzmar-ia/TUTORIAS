using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TUTORIAS
{
    internal class CalculadoraEdad
    {
        public int anoNacimiento { get; set; }
        public int mesNacimiento { get; set; }
        public int anoActual { get; set; }
        public int mesActual { get; set; }

        public string CalcularEdad()
        {
            int anos = anoActual - anoNacimiento;
            int meses = mesNacimiento - mesActual;

            if (meses < 0)
            {
                anos--;
                meses += 12;
            }

            return $"Edad: {anos} años y {meses} meses cumplidos.";
        }
    }
}
