using System;
using System.Collections.Generic;

namespace JogoHeroi
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Jogo de Heróis ===\n");

            // Criando uma lista de heróis
            List<Heroi> herois = new List<Heroi>();

            // Instanciando heróis de diferentes tipos
            Heroi mago = new Heroi("Gandalf", 300, "mago");
            Heroi guerreiro = new Heroi("Arthas", 35, "guerreiro");
            Heroi monge = new Heroi("Liu Kang", 28, "monge");
            Heroi ninja = new Heroi("Naruto", 17, "ninja");

            // Adicionando heróis à lista
            herois.Add(mago);
            herois.Add(guerreiro);
            herois.Add(monge);
            herois.Add(ninja);

            // Laço de repetição para exibir informações e ataques
            foreach (var heroi in herois)
            {
                Console.WriteLine($"Herói: {heroi.Nome}");
                Console.WriteLine($"Idade: {heroi.Idade} anos");
                Console.WriteLine($"Tipo: {heroi.Tipo}");
                heroi.Atacar();
                Console.WriteLine();
            }

            // Demonstração com estrutura de decisão e loop
            Console.WriteLine("=== Simulação de Batalha ===\n");
            
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"Rodada {i + 1}:");
                
                // Cada herói ataca
                foreach (var heroi in herois)
                {
                    heroi.Atacar();
                }
                Console.WriteLine();
            }

            Console.WriteLine("Pressione qualquer tecla para sair...");
            Console.ReadKey();
        }
    }
}
