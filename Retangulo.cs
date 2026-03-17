using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace _16._03
{
    public class Retangulo : Forma
    {
        private double largura { get; set; }
        private double altura { get; set; }

        public override void CalcularArea()
        {
            Console.WriteLine("calculando Área do Retangulo");
        }
        public override void CalcularPerimetro()
        {
            Console.WriteLine("Calculando Perimetro");
        }
    }
}