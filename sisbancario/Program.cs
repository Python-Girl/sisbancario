using System;

namespace SistemaBancario
{
    public class Conta
    {
        public double Saldo { get; protected set; }

        public virtual void Depositar(double valor)
        {
            if (valor > 0) Saldo += valor;
        }

        public virtual void Sacar(double valor)
        {
            if (valor > 0) Saldo -= valor;
        }
    }

    public class ContaCaixinha : Conta
    {
        public override void Depositar(double valor)
        {
            if (valor < 1.00)
            {
                Console.WriteLine("ERRO: Depositos nao podem ser inferiores a R$ 1,00.");
                return;
            }

            this.Saldo += valor + 1.00;
            Console.WriteLine($"SUCESSO - Depositado: R$ {valor:F2} (+ R$ 1,00 bonus). Saldo atual: R$ {this.Saldo:F2}");
        }

        public override void Sacar(double valor)
        {
            this.Saldo -= (valor + 5.00);
            Console.WriteLine($"SUCESSO - Sacado: R$ {valor:F2} (+ R$ 5,00 taxa). Saldo atual: R$ {this.Saldo:F2}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            ContaCaixinha caixinha = new ContaCaixinha();
            bool executando = true;

            while (executando)
            {
                Console.WriteLine("\n=== MENU CONTA CAIXINHA ===");
                Console.WriteLine($"Saldo Atual: R$ {caixinha.Saldo:F2}");
                Console.WriteLine("1 - Depositar");
                Console.WriteLine("2 - Sacar");
                Console.WriteLine("3 - Sair");
                Console.Write("Escolha uma opcao: ");

                string opcao = Console.ReadLine();

                if (opcao == "1")
                {
                    Console.Write("Digite o valor do deposito: ");
                    if (double.TryParse(Console.ReadLine(), out double valorDep))
                    {
                        caixinha.Depositar(valorDep);
                    }
                }
                else if (opcao == "2")
                {
                    Console.Write("Digite o valor do saque: ");
                    if (double.TryParse(Console.ReadLine(), out double valorSaq))
                    {
                        caixinha.Sacar(valorSaq);
                    }
                }
                else if (opcao == "3")
                {
                    executando = false;
                }
                else
                {
                    Console.WriteLine("Opcao invalida!");
                }
            }
        }
    }
}