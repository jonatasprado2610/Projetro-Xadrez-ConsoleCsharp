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
            try
            {
              PartidaDeXadrez partida = new PartidaDeXadrez();

                while (!partida.terminda) {
                    Tela.imprimirTabuleiro(partida.tab);

                    Console.WriteLine();
                Console.Write("Origem: ");
                Posicao origem = Tela.lerPosicaoXadrex().toPosicao();
                Console.WriteLine("Destino: ");
                Posicao destino = Tela.lerPosicaoXadrex().toPosicao();

                partida.executarMovimento(origem, destino);
                }
                
            }
            catch (TabuleiroExeception e)
            {
                Console.WriteLine(e.Message);
            }

        }
    }
}