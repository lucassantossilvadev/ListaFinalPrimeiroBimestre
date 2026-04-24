namespace ExercicioQuatro
{
    public class Program
    {
        static void Main(string[] args)
        {
            CalculadoraDeSalario calculadora = new CalculadoraDeSalario();

            calculadora.ReceberDados();
            
            Console.WriteLine("Digite o percentual de aumento (ex: 10 para 10%):");
            double percentualAumento = double.Parse(Console.ReadLine());
            calculadora.CalcularAumento(percentualAumento);

            Console.WriteLine("Digite o percentual de desconto (ex: 5 para 5%):");
            double percentualDesconto = double.Parse(Console.ReadLine());
            calculadora.CalcularDesconto(percentualDesconto);

            calculadora.MostrarSalario();
        }
    }
}
