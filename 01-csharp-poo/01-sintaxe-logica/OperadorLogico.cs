using System;

namespace PrimeiroProjeto
{
    // Título: Operadores Lógicos e Precedência em C#
    // Função Geral: Demonstra como combinar expressões booleanas utilizando os operadores
    // E (&&), OU (||) e NÃO (!), além de evidenciar a ordem de precedência entre eles.
    class Program
    {
        static void Main(string[] args)
        {
            // Operador OU (||): basta que UMA das condições seja verdadeira para o resultado ser true
            // 2 > 3 (false) OU 4 != 5 (true) => true
            bool c1 = 2 > 3 || 4 != 5;

            // Operador NÃO (!) inverte o valor lógico; operador E (&&) exige que AMBAS sejam verdadeiras
            // !(false) vira true E true => true
            bool c2 = !(2 > 3) && 4 != 5;

            Console.WriteLine(c1);
            Console.WriteLine(c2);
            Console.WriteLine("--------------");

            // Expressão relacional simples: 10 é menor que 5? => false
            bool c3 = 10 < 5;

            // Precedência de operadores: o && (E) é avaliado ANTES do || (OU)
            // Primeiro resolve (c2 && c3) -> (true && false) = false
            // Depois resolve (c1 || false) -> (true || false) = true
            bool c4 = c1 || c2 && c3;

            Console.WriteLine(c3);
            Console.WriteLine(c4);
        }
    }
}
