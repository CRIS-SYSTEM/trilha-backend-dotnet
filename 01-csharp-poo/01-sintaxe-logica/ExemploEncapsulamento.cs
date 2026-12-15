using System;

namespace MyCompiler
{
    // Título: Exemplo de Encapsulamento em C# (Conta Bancária)
    // Função Geral: Demonstra como proteger dados sensíveis (como o saldo de uma conta)
    // usando atributos privados e métodos públicos para controlar alterações.
    class ContaBancaria
    {
        // Propriedade autoimplementada: permite ler e alterar o nome do titular livremente
        public string Titular { get; set; }

        // Atributo privado: impede que o saldo seja alterado diretamente de fora da classe
        private double _saldo;

        // Método público para adicionar valores ao saldo de forma controlada
        public void Deposito(double quantia)
        {
            if (quantia > 0)
            {
                _saldo += quantia;
            }
        }

        // Método público apenas para consultar o valor atual do saldo
        public double GetSaldo()
        {
            return _saldo;
        }

        // Ponto de entrada do programa para testar a classe
        public static void Main(string[] args)
        {
            ContaBancaria conta = new ContaBancaria();
            conta.Titular = "Maria Silva";
            conta.Deposito(500.00);

            Console.WriteLine($"Titular: {conta.Titular}");
            Console.WriteLine($"Saldo atual: R$ {conta.GetSaldo():F2}");
        }
    }
}
