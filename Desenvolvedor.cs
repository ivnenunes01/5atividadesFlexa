using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace _16._03
{
    public class Desenvolvedor : Funcionario
    {
        public override void CalcularBonus()
        {
            Console.WriteLine("Calculando o Bônus do Desenvolvedor!");
        }
        
    }
}