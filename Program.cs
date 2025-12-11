using System;

namespace JogoAdivinhacao
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("🎯 === JOGO DE ADIVINHAÇÃO === 🎯\n");

            // Gera número aleatório entre 1 e 50
            Random random = new Random();
            int numeroSecreto = random.Next(1, 51); // 1 a 50 inclusive

            // Configurações do jogo
            int tentativasMaximas = 5;
            int tentativaAtual = 0;
            bool acertou = false;

            Console.WriteLine("🎲 Pensei em um número entre 1 e 50!");
            Console.WriteLine($"🎯 Você tem {tentativasMaximas} tentativas para adivinhar.\n");

            // Loop principal do jogo
            while (tentativaAtual < tentativasMaximas && !acertou)
            {
                tentativaAtual++;
                Console.WriteLine($"=== TENTATIVA {tentativaAtual}/{tentativasMaximas} ===");

                try
                {
                    // Solicita o palpite do usuário
                    Console.Write("Digite seu palpite (1-50): ");
                    string entrada = Console.ReadLine();

                    // Verifica se a entrada não está vazia
                    if (string.IsNullOrWhiteSpace(entrada))
                    {
                        Console.WriteLine("❌ Erro: Você deve digitar um número!\n");
                        tentativaAtual--; // Não conta como tentativa
                        continue;
                    }

                    // Converte para número
                    int palpite = int.Parse(entrada);

                    // Verifica se está no intervalo válido
                    if (palpite < 1 || palpite > 50)
                    {
                        Console.WriteLine("❌ Erro: O número deve estar entre 1 e 50!\n");
                        tentativaAtual--; // Não conta como tentativa
                        continue;
                    }

                    // Verifica o palpite
                    if (palpite == numeroSecreto)
                    {
                        acertou = true;
                        Console.WriteLine($"🎉 PARABÉNS! Você acertou o número {numeroSecreto}!");
                        Console.WriteLine($"🏆 Você conseguiu em {tentativaAtual} tentativa(s)!");
                    }
                    else if (palpite < numeroSecreto)
                    {
                        Console.WriteLine("📈 Muito baixo! Tente um número maior.\n");
                    }
                    else
                    {
                        Console.WriteLine("📉 Muito alto! Tente um número menor.\n");
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("❌ Erro: Digite apenas números inteiros!\n");
                    tentativaAtual--; // Não conta como tentativa
                }
                catch (OverflowException)
                {
                    Console.WriteLine("❌ Erro: Número muito grande! Digite entre 1 e 50.\n");
                    tentativaAtual--; // Não conta como tentativa
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Erro inesperado: {ex.Message}\n");
                    tentativaAtual--; // Não conta como tentativa
                }
            }

            // Resultado final
            if (!acertou)
            {
                Console.WriteLine("💔 Que pena! Suas tentativas acabaram.");
                Console.WriteLine($"🎯 O número secreto era: {numeroSecreto}");
            }

            Console.WriteLine("\n🎮 Obrigado por jogar!");
            Console.WriteLine("Pressione qualquer tecla para sair...");
            Console.ReadKey();
        }
    }
}