using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace _16._03
{
    public class Arqueiro : Personagem
    {
        public override void Atacar()
        {
            Console.WriteLine("Arqueiro atacando 🏹");
        }
        public void Defender()
        {
            Console.WriteLine("Arqueiro Defendendo o ataque ");
        }
    }
}