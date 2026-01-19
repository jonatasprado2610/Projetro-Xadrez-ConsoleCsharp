using System;
using System.Reflection;
using tabuleiro;
using xadrez;

namespace xadrez_console
{
    class Program
    {
        static void Main(string[] args)
        {

            PosicaoXadrez pos = new PosicaoXadrez('d', 3);
            Console.WriteLine(pos);
            Console.WriteLine(pos.toPosicao());
        }
    }
}