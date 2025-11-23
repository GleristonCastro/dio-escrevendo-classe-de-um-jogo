# 3️⃣ Escrevendo as Classes de um Jogo

Projeto desenvolvido para criar um sistema de heróis em C# com diferentes tipos de personagens e seus respectivos ataques.

## 📋 Descrição

Este programa implementa uma classe genérica `Heroi` que representa personagens de uma aventura. Cada herói possui características próprias e um método de ataque específico baseado em seu tipo.

## 🎯 Funcionalidades

- **Classe Heroi** com propriedades:

  - `Nome`: nome do herói
  - `Idade`: idade do herói
  - `Tipo`: tipo do herói (mago, guerreiro, monge, ninja)

- **Método Atacar()**: exibe uma mensagem de ataque específica para cada tipo de herói

## 🗡️ Tipos de Heróis e Ataques

| Tipo      | Ataque              |
| --------- | ------------------- |
| Mago      | usou magia          |
| Guerreiro | usou espada         |
| Monge     | usou artes marciais |
| Ninja     | usou shuriken       |

## 💻 Conceitos Utilizados

- ✅ Variáveis
- ✅ Operadores
- ✅ Laços de repetição (`foreach`, `for`)
- ✅ Estruturas de decisões (`switch`, `if`)
- ✅ Funções/Métodos
- ✅ Classes e Objetos
- ✅ Propriedades
- ✅ Construtores
- ✅ Listas genéricas

## 🚀 Como Executar

### Pré-requisitos

- .NET SDK instalado (versão 5.0 ou superior)

### Passos para execução

1. Clone ou baixe o repositório
2. Navegue até a pasta do projeto:

   ```bash
   cd dio-escrevendo-classe-de-um-jogo
   ```

3. Compile o projeto:

   ```bash
   csc /out:JogoHeroi.exe Program.cs Heroi.cs
   ```

4. Execute o programa:
   ```bash
   ./JogoHeroi.exe
   ```

### Alternativa usando dotnet

Se preferir usar o dotnet CLI, crie um arquivo de projeto:

```bash
dotnet new console -n JogoHeroi
```

Copie os arquivos `Heroi.cs` e `Program.cs` para a pasta do projeto e execute:

```bash
dotnet run
```

## 📤 Saída Esperada

```
=== Jogo de Heróis ===

Herói: Gandalf
Idade: 300 anos
Tipo: mago
o mago atacou usando usou magia

Herói: Arthas
Idade: 35 anos
Tipo: guerreiro
o guerreiro atacou usando usou espada

Herói: Liu Kang
Idade: 28 anos
Tipo: monge
o monge atacou usando usou artes marciais

Herói: Naruto
Idade: 17 anos
Tipo: ninja
o ninja atacou usando usou shuriken

=== Simulação de Batalha ===

Rodada 1:
o mago atacou usando usou magia
o guerreiro atacou usando usou espada
o monge atacou usando usou artes marciais
o ninja atacou usando usou shuriken
...
```

## 📁 Estrutura do Projeto

```
dio-escrevendo-classe-de-um-jogo/
│
├── Heroi.cs          # Classe principal do herói
├── Program.cs        # Programa principal com exemplos
└── README.md         # Documentação do projeto
```

## 🎓 Aprendizado

Este projeto demonstra conceitos fundamentais de programação orientada a objetos em C#:

- **Encapsulamento**: propriedades públicas com getters e setters
- **Abstração**: classe genérica que representa diferentes tipos de heróis
- **Reutilização**: método que adapta seu comportamento baseado no tipo
- **Boas práticas**: uso de switch case, listas genéricas e laços de repetição

## 👨‍💻 Autor

Gleriston Casstro - Projeto desenvolvido como parte do desafio de código da Digital Innovation One (DIO).

## 📝 Licença

Este projeto é de código aberto e está disponível para fins educacionais.
