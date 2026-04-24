using System;
using System.Globalization;

namespace ExercicioCinco
{
    public class Reserva
    {
        public int NumeroReserva;
        public int QuantidadeDiarias;
        public double ValorDiaria;
        public double ValorTotal;

        public void ReceberDadosReserva()
        {
            Console.WriteLine("\n--- Dados da Reserva ---");
            Console.Write("Número da Reserva: ");
            NumeroReserva = int.Parse(Console.ReadLine());
            Console.Write("Quantidade de Diárias: ");
            QuantidadeDiarias = int.Parse(Console.ReadLine());
            Console.Write("Valor da Diária: ");
            ValorDiaria = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
        }

        public void CalcularTotal()
        {
            ValorTotal = QuantidadeDiarias * ValorDiaria;
        }

        
        public void AplicarDesconto(double percentual)
        {
            double desconto = ValorTotal * (percentual / 100);
            ValorTotal -= desconto;
            Console.WriteLine($"Desconto de {percentual}% aplicado ao total.");
        }

        public void MostrarReserva()
        {
            Console.WriteLine("\n--- Resumo da Reserva ---");
            Console.WriteLine($"Reserva nº: {NumeroReserva}");
            Console.WriteLine($"Diárias: {QuantidadeDiarias}");
            Console.WriteLine($"Valor da Diária: R$ {ValorDiaria.ToString("F2", CultureInfo.InvariantCulture)}");
            Console.WriteLine($"Valor Total: R$ {ValorTotal.ToString("F2", CultureInfo.InvariantCulture)}");
        }
    }
}