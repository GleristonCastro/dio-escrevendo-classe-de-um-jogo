using System;

namespace JogoHeroi
{
    public class Heroi
    {
        // Propriedades
        public string Nome { get; set; }
        public int Idade { get; set; }
        public string Tipo { get; set; }

        // Construtor
        public Heroi(string nome, int idade, string tipo)
        {
            Nome = nome;
            Idade = idade;
            Tipo = tipo;
        }

        // Método atacar
        public void Atacar()
        {
            string ataque = "";

            // Estrutura de decisão para determinar o ataque conforme o tipo
            switch (Tipo.ToLower())
            {
                case "mago":
                    ataque = "usou magia";
                    break;
                case "guerreiro":
                    ataque = "usou espada";
                    break;
                case "monge":
                    ataque = "usou artes marciais";
                    break;
                case "ninja":
                    ataque = "usou shuriken";
                    break;
                default:
                    ataque = "usou ataque básico";
                    break;
            }

            // Exibir mensagem
            Console.WriteLine($"o {Tipo} atacou usando {ataque}");
        }
    }
}
