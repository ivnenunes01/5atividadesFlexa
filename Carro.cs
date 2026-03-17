using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace _16._03
{
    public class Carro : Veiculo
    {
        public void Liga()
        {
            Console.WriteLine("Carro ligado");
        }
        
        public override void Buzinar()
        {
            Console.WriteLine(" BIIIIII BIIIIII🔊");
        }
        public void Desliga()
        {
            Console.WriteLine("Desligando carro...");
        }
    }
}