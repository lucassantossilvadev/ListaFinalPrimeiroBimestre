using System;

namespace ExercicioCinco
{
    public class Program
    {
        static void Main(string[] args)
        {

            Hospede hospede = new Hospede();
            hospede.ReceberDados();
            hospede.MostrarDados();
            Console.WriteLine("\nDigite o novo telefone para atualizar:");
            string telefoneDigitado = Console.ReadLine();
            hospede.AtualizarTelefone(telefoneDigitado);
            hospede.MostrarDados();


            Reserva reserva = new Reserva();
            reserva.ReceberDadosReserva();
            reserva.CalcularTotal();
            Console.WriteLine("Digite o percentual de desconto (ex: 10 para 10%): ");
            double percentual = double.Parse(Console.ReadLine());
            reserva.AplicarDesconto(percentual);
            reserva.MostrarReserva();
        }
    }
}