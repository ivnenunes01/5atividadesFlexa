using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace _16._03
{
        public abstract class Animal
    {
        private string Nome { get; set; }
        private int idade { get; set; }

        public void comer()
    {
        
    }
        public void dormir()
    {
        
    }
        public abstract void emitirSom();
    
    }
}