using System;
using System.Globalization;

namespace ExercicioQuatro
{
    public class CalculadoraDeSalario
    {
        public string NomeFuncionario;
        public double SalarioBase;
        public double SalarioFinal;

        public void ReceberDados()
        {
            Console.Write("Digite o nome do funcionário: ");
            NomeFuncionario = Console.ReadLine();
            Console.Write("Digite o salário base do funcionário: ");
            SalarioBase = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            SalarioFinal = SalarioBase;
        }

        public void CalcularAumento(double percentual)
        {
            double aumento = SalarioBase * (percentual / 100);
            SalarioFinal += aumento;
            Console.WriteLine($"Aumento de {percentual}% aplicado.");
        }

        public void CalcularDesconto(double percentual)
        {
            double desconto = SalarioBase * (percentual / 100);
            SalarioFinal -= desconto;
            Console.WriteLine($"Desconto de {percentual}% aplicado.");
        }

        public void MostrarSalario()
        {
            Console.WriteLine("Nome do Funcionário: " + NomeFuncionario);
            Console.WriteLine("Salário Base: " + SalarioBase.ToString("F2", CultureInfo.InvariantCulture));
            Console.WriteLine("Salário Final: " + SalarioFinal.ToString("F2", CultureInfo.InvariantCulture));
        }

    }
}
