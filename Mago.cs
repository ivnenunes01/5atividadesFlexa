using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace _16._03
{
    public class Mago : Personagem
    {
        public override void Atacar()
        {
            Console.WriteLine("Mago atacando 🧝");
        }
        public void Defender()
        {
            Console.WriteLine("Mago Defendendo o ataque ");
        }
    }
}