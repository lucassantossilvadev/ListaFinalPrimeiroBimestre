using System;
using System.Globalization;


namespace ExercicioTres
{
    public class Produto
    {
        public int CodigoDoProduto;
        public string NomeDoProduto;
        public double PrecoDoProduto;
        public int QuantidadeEmEstoque;

        public void ReceberDados()
        {
            Console.WriteLine("Digite o código do produto:");
            CodigoDoProduto = int.Parse(Console.ReadLine());
            Console.WriteLine("Digite o nome do produto:");
            NomeDoProduto = Console.ReadLine();
            Console.WriteLine("Digite o preço do produto:");
            PrecoDoProduto = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            Console.WriteLine("Digite a quantidade inicial em estoque:");
            QuantidadeEmEstoque = int.Parse(Console.ReadLine());

        }
        public void AdicionarEstoque()
        {
            Console.WriteLine("Digite a quantidade a ser adicionada ao estoque:");
            int quantidadeAdicionar = int.Parse(Console.ReadLine());
            QuantidadeEmEstoque += quantidadeAdicionar;
        }
        public void RemoverEstoque()
        {
            Console.WriteLine("Digite a quantidade a ser removida do estoque:");
            int quantidadeRemover = int.Parse(Console.ReadLine());

            if (quantidadeRemover <= QuantidadeEmEstoque)
            {
                QuantidadeEmEstoque -= quantidadeRemover;
                Console.WriteLine("Quantidade removida com sucesso. Estoque atualizado.");
            }
            else
            {
                Console.WriteLine("Quantidade insuficiente em estoque. Operação cancelada.");
            }
        }
        public void MostrarProduto()
        {
            Console.WriteLine("Código do Produto: " + CodigoDoProduto);
            Console.WriteLine("Nome do Produto: " + NomeDoProduto);
            Console.WriteLine("Preço do Produto: " + PrecoDoProduto.ToString("F2",CultureInfo.InvariantCulture));
            Console.WriteLine("Quantidade em Estoque: " + QuantidadeEmEstoque);
        }
    }
}