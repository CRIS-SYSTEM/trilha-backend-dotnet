using System;
using System.Globalization;

namespace PrimeiroProjeto
{
    // Título: Operadores Aritméticos, Atribuição Cumulativa e Entrada de Dados em C#
    // Função Geral: Demonstra expressões matemáticas (incluindo Bhaskara), operadores de atribuição
    // e leitura de dados pelo teclado com conversão de tipos (Parse) e divisão de strings (Split).
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== 1. OPERADORES ARITMÉTICOS E BHASKARA ===");
            OperadoresAritmeticos();

            Console.WriteLine("\n=== 2. OPERADORES DE ATRIBUIÇÃO ===");
            OperadoresAtribuicao();

            // Descomente as chamadas abaixo quando quiser testar a digitação no console:
            // Console.WriteLine("\n=== 3. ENTRADA DE DADOS (TEXTOS E SPLIT) ===");
            // EntradaDadosTexto();

            // Console.WriteLine("\n=== 4. ENTRADA DE DADOS (CONVERSÃO DE TIPOS) ===");
            // EntradaDadosTipados();
        }

        // Bloco 1: Precedência matemática, resto da divisão (%) e funções Math.Pow / Math.Sqrt
        static void OperadoresAritmeticos()
        {
            int n1 = 3 + 4 * 2;          // Multiplicação ocorre antes da soma (11)
            int n2 = (3 + 4) * 2;        // Parênteses forçam a soma primeiro (14)
            int n3 = 17 % 3;             // Resto da divisão inteira (2)
            double n4 = 10.0 / 8.0;      // Divisão com ponto flutuante (1.25)

            // Cálculo das raízes de uma equação do 2º grau (Fórmula de Bhaskara)
            double a = 1.0, b = -3.0, c = -4.0;
            double delta = Math.Pow(b, 2.0) - 4.0 * a * c;
            double x1 = (-b + Math.Sqrt(delta)) / (2.0 * a);
            double x2 = (-b - Math.Sqrt(delta)) / (2.0 * a);

            Console.WriteLine(n1);
            Console.WriteLine(n2);
            Console.WriteLine(n3);
            Console.WriteLine(n4);
            Console.WriteLine(delta);
            Console.WriteLine(x1);
            Console.WriteLine(x2);
        }

        // Bloco 2: Atribuição cumulativa com números (+=, *=) e concatenação de strings (+=)
        static void OperadoresAtribuicao()
        {
            int a = 10;
            Console.WriteLine(a);
            a += 2; // Equivale a: a = a + 2 (12)
            Console.WriteLine(a);
            a *= 3; // Equivale a: a = a * 3 (36)
            Console.WriteLine(a);

            string s = "ABC";
            Console.WriteLine(s);
            s += "DEF"; // Concatena texto ao final da string ("ABCDEF")
            Console.WriteLine(s);
        }

        // Bloco 3: Leitura de linhas inteiras e separação de palavras na mesma linha com Split(' ')
        static void EntradaDadosTexto()
        {
            string frase = Console.ReadLine();
            string x = Console.ReadLine();
            string y = Console.ReadLine();
            string z = Console.ReadLine();

            // Lê três palavras separadas por espaço na mesma linha e guarda em um vetor
            string[] v = Console.ReadLine().Split(' ');
            string a = v[0];
            string b = v[1];
            string c = v[2];

            Console.WriteLine("Você digitou: ");
            Console.WriteLine(frase);
            Console.WriteLine(x);
            Console.WriteLine(y);
            Console.WriteLine(z);
            Console.WriteLine(a);
            Console.WriteLine(b);
            Console.WriteLine(c);
        }

        // Bloco 4: Leitura com conversão explícita (int.Parse, char.Parse, double.Parse)
        static void EntradaDadosTipados()
        {
            int n1 = int.Parse(Console.ReadLine());
            char ch = char.Parse(Console.ReadLine());
            double n2 = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            // Lê nome, sexo, idade e altura na mesma linha separados por espaço (Ex: Maria F 23 1.68)
            string[] vet = Console.ReadLine().Split(' ');
            string nome = vet[0];
            char sexo = char.Parse(vet[1]);
            int idade = int.Parse(vet[2]);
            double altura = double.Parse(vet[3], CultureInfo.InvariantCulture);

            Console.WriteLine("Você digitou:");
            Console.WriteLine(n1);
            Console.WriteLine(ch);
            Console.WriteLine(n2.ToString("F2", CultureInfo.InvariantCulture));
            Console.WriteLine(nome);
            Console.WriteLine(sexo);
            Console.WriteLine(idade);
            Console.WriteLine(altura.ToString("F2", CultureInfo.InvariantCulture));
            //FIM
        }
    }
}
