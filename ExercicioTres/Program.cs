namespace ExercicioTres
{
    public class Program
    {
        static void Main(string[] args)
        {
            Produto produto = new Produto();

            produto.ReceberDados();
            produto.AdicionarEstoque();
            produto.RemoverEstoque();
            produto.MostrarProduto();
        }
    }
}
