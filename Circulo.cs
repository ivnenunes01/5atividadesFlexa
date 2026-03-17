using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace _16._03
{
    public class Circulo : Forma
    {
        private double raio { get; set; }

        public override void CalcularArea()
        {
            Console.WriteLine(" A area do circulo é calculado");
        }
        public override void CalcularPerimetro()
        {
            Console.WriteLine(" Calculando Perimetro do Circulo");
        }
    }
}
