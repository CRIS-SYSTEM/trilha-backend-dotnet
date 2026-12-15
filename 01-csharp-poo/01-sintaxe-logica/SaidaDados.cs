using System;
using System.Globalization;

namespace PrimeiroProjeto
{
    // Título: Saída de Dados, Formatação Numérica e Concatenação em C#
    // Função Geral: Demonstra como exibir valores no console, controlar casas decimais,
    // aplicar cultura invariante (ponto no lugar de vírgula) e combinar textos com variáveis
    // usando placeholders, interpolação e concatenação.
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Declaração e inicialização das variáveis básicas
            char genero = 'F';
            int idade = 32;
            double saldo = 10.35784;
            string nome = "Maria";

            // 2. Diferença entre Write (mesma linha) e WriteLine (quebra de linha)
            Console.Write("Bom dia!");
            Console.WriteLine("Boa tarde!");
            Console.WriteLine("Boa noite!");
            Console.WriteLine("---------------------------");

            // 3. Exibição simples e formatação de casas decimais
            Console.WriteLine(genero);
            Console.WriteLine(idade);
            Console.WriteLine(saldo); // Valor completo sem formatação
            Console.WriteLine(nome);
            Console.WriteLine(saldo.ToString("F2")); // 2 casas decimais (usa padrão do sistema: vírgula)
            Console.WriteLine(saldo.ToString("F4")); // 4 casas decimais
            Console.WriteLine(saldo.ToString("F4", CultureInfo.InvariantCulture)); // Força o uso do ponto (.)

            Console.WriteLine("---------------------------");

            // 4. Três formas de montar frases com variáveis no C#:

            // Forma A: Placeholders ({0}, {1}, {2})
            Console.WriteLine("{0} tem {1} anos e tem saldo igual a {2:F2} reais", nome, idade, saldo);

            // Forma B: Interpolação de strings ($"...") - Mais moderna e recomendada
            Console.WriteLine($"{nome} tem {idade} anos e tem saldo igual a {saldo:F2} reais");

            // Forma C: Concatenação tradicional com sinal de soma (+)
            Console.WriteLine(nome + " tem " + idade + " anos e tem saldo igual a "
                + saldo.ToString("F2", CultureInfo.InvariantCulture) + " reais");
        }
    }
}
