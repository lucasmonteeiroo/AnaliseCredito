
using System;

namespace AnaliseCredito
{
    class Program
    {
        static void Main(string[] args)
        {
            decimal valor;
            decimal rendaMensal;
            decimal valorParcela;
            decimal parcelaMaxima;
            int parcelas;

            Console.WriteLine("=== ANALISE DE CREDITO ===");
            Console.WriteLine();

            Console.Write("Digite o valor desejado: ");
            valor = Convert.ToDecimal(Console.ReadLine());

            Console.Write("Digite a quantidade de parcelas: ");
            parcelas = Convert.ToInt32(Console.ReadLine());

            Console.Write("Digite sua renda mensal: ");
            rendaMensal = Convert.ToDecimal(Console.ReadLine());

            Console.WriteLine();

            valorParcela = valor / parcelas;
            parcelaMaxima = rendaMensal * 0.30m;

            Console.WriteLine("Valor de cada parcela: " + valorParcela.ToString("C"));
            Console.WriteLine("Valor maximo permitido: " + parcelaMaxima.ToString("C"));

            Console.WriteLine();

            if (valorParcela <= parcelaMaxima)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Parabens! Seu credito foi aprovado!");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Seu credito nao foi aprovado.");
            }

            Console.ResetColor();

            Console.WriteLine();
            Console.WriteLine("Obrigado por utilizar meu programa!");
            Console.WriteLine("Pressione ENTER para sair.");
            Console.ReadKey();
        }
    }
}
