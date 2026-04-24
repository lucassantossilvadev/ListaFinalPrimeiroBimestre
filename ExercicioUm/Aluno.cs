using System;

namespace ExercicioUm
{
    public class Aluno
    {
        public int RA;
        public string Nome;
        public double NotaProva;
        public double NotaTrabalho;
        public double NotaFinal;

        public void ReceberDados()
        {
            Console.Write("Digite o RA: ");
            RA = int.Parse(Console.ReadLine());

            Console.Write("Digite o Nome: ");
            Nome = Console.ReadLine();

            Console.Write("Digite a Nota da Prova: ");
            NotaProva = double.Parse(Console.ReadLine());

            Console.Write("Digite a Nota do Trabalho: ");
            NotaTrabalho = double.Parse(Console.ReadLine());
        }

        public void CalcularMedia()
        {
            NotaFinal = (NotaProva + NotaTrabalho) / 2;
        }

        public bool CalcularNotaFinal()
        {
            if (NotaFinal >= 7)
            {
                Console.WriteLine("Aluno aprovado diretamente!");
                return true;
            }
            else
            {
                double notaNecessaria = 10 - NotaFinal;

                Console.WriteLine("Aluno precisa fazer a prova final.");
                Console.WriteLine("Nota necessária na prova final: " + notaNecessaria);

                return false;
            }
        }

        public void ImprimirNotaFinal()
        {
            Console.WriteLine("Nota final: " + NotaFinal);
        }
    }
}