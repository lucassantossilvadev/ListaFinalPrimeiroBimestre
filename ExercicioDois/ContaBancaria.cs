using System;


namespace ExercicioDois
{
    public class ContaBancaria
    {
        public string nomeTitular;
        public int numeroConta;
        public double saldoAtual;

        public void ReceberDados()
        {
            Console.WriteLine("Digite o nome do titular da conta:");
            nomeTitular = Console.ReadLine();

            Console.WriteLine("Digite o número da conta:");
            numeroConta = int.Parse(Console.ReadLine());

            Console.WriteLine("Digite o saldo inicial da conta:");
            saldoAtual = double.Parse(Console.ReadLine());

        }

        public void Depositar()
        {
            Console.WriteLine("Digite o valor a ser depositado:");
            double valorDeposito = double.Parse(Console.ReadLine());

            saldoAtual += valorDeposito;

            Console.WriteLine("Depósito realizado com sucesso.");
            Console.WriteLine("Seu saldo atualizado agora é: " + saldoAtual);
        }
        public void Sacar()
        {
            Console.WriteLine("Digite o valor a ser sacado:");
            double valorSaque = double.Parse(Console.ReadLine());

            if (valorSaque <= saldoAtual)
            {
                saldoAtual -= valorSaque;
                Console.WriteLine("Saque realizado com sucesso.");
            }
            else
            {
                Console.WriteLine("Saldo Insuficiente!");
            }
        }
        public void MostrarSaldo()
        {
            Console.WriteLine("Número da conta: " + numeroConta);
            Console.WriteLine("Nome do titular: " + nomeTitular);
            Console.WriteLine("Seu saldo atual é: " + saldoAtual);
        }
    }
}
