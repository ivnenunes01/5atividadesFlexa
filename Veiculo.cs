using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace _16._03
{
    public abstract class Veiculo
    {
        private string? Marca  { get; set; }
        private string? Modelo { get; set; }
        private int Ano { get; set; }

        public void Liga()
        {
            
        }

        public void Desliga()
        {
            
        }

        public abstract void Buzinar();
    }
}