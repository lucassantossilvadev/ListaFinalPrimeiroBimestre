using System;

namespace ExercicioDois
{
    public class Program
    {
        static void Main(string[] args)
        {
            ContaBancaria conta = new ContaBancaria();

            conta.ReceberDados();
            conta.Depositar();
            conta.Sacar();
            conta.MostrarSaldo();

        }
    }
}
