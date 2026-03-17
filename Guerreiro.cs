using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace _16._03
{
    public class Guerreiro : Personagem
    {
        public override void Atacar()
        {
            Console.WriteLine("Guerreiro atacando ⚔️");
        }
        public void Defender()
        {
            Console.WriteLine("Guerreiro Defendendo o ataque");
        }
    }
}