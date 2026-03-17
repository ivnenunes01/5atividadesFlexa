using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace _16._03
{
    public abstract class Funcionario
    {
        private string? Nome { get; set; }
        private int Salario { get; set; }

        public void Trabalhar()
        {
            
        }
        public abstract void CalcularBonus();
    }
}