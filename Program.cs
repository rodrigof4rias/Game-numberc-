using System;
// A classe principal do nosso programa
// o main é o ponto de entrada do nosso programa C#
// --- preparação do jogo ---

// cria o obejeto randon (nuemro aleaório)
Random numeroAleatorio = new Random();

// gera o numero de secreto de 1 a 100 o 101 é exclusivo
int numeroSecreto = numeroAleatorio.Next(1, 101);

// var para armazenar o paplpite do jogador
int palpite = 0;

// var para contar o numero de tentativas
int tentativas = 0;

// mensagem de boas-vindas
Console.WriteLine("--- Bem-vindo ao Jogo de Adivinhação! ---");
Console.WriteLine("Eu gerei um número secreto entre 1 e 100. Tente adivinhar!");
Console.WriteLine("--------------------------------------------");

// --- loop princial do e while---

do
{
    // pede ao jogador para digitar um número
    Console.Write("Digite o seu palpite: ");

    // lê o que o jogador digitou (vem como texto)
    string inputUsuario = Console.ReadLine() ?? "";

    // tenta converter o texto para um número inteiro
    // int.TryParse é mais seguro que int.Parse, pois não quebra o programa se o usuário digitar algo que não seja um número
    if (int.TryParse(inputUsuario, out palpite))
    {
        // incrementa o contador de tentativas
        tentativas++;

        // --- verificando o Palpite (if-else) ---
        if (palpite > numeroSecreto)
        {
            Console.WriteLine("O número secreto é MENOR. Tente de novo!");
        }
        else if (palpite < numeroSecreto)
        {
            Console.WriteLine("O número secreto é MAIOR. Tente de novo!");
        }
    }
    else
    {
        Console.WriteLine("Entrada inválida. Por favor, digite um número.");
    }

    Console.WriteLine(); // adiciona uma linha em branco para melhorar a leitura

} while (palpite != numeroSecreto); // o loop continua ENQUANTO o palpite for DIFERENTE do número secreto

// --- 4. fim do Jogo ---

Console.WriteLine("=================================================");
Console.WriteLine($"PARABÉNS! Você acertou! O número secreto era {numeroSecreto}.");
Console.WriteLine($"Você precisou de {tentativas} tentativa(s).");
Console.WriteLine("Fim do jogo!");
Console.WriteLine("=================================================");
