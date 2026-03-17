using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace _16._03
{
    public class Moto : Veiculo
    {
        public void Liga()
        {
            Console.WriteLine("Moto ligada");
        }
        public override void Buzinar()
        {
            Console.WriteLine(" PIIIIII PIIIII🔊");
        }
        public void Desliga()
        {
            Console.WriteLine("Desligando a moto...");
        }
    }
}