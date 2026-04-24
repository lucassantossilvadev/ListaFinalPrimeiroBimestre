public class Produto
{
    private double _precoUnitario;
    private int _quantidade;

    public string Descricao { get; set; }

    public double PrecoUnitario
    {
        get { return _precoUnitario; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Preço não pode ser negativo.");
            _precoUnitario = value;
        }
    }

    public int Quantidade
    {
        get { return _quantidade; }
        set
        {
            if (value <= 0)
                throw new ArgumentException("Quantidade deve ser maior que zero.");
            _quantidade = value;
        }
    }

    public Produto(string descricao, double precoUnitario, int quantidade)
    {
        Descricao = descricao;
        PrecoUnitario = precoUnitario;
        Quantidade = quantidade;
    }

    public void ExibirDados()
    {
        Console.WriteLine($"Produto: {Descricao} | Preço: R${PrecoUnitario:F2} | Qtd: {Quantidade}");
    }

    public double CalcularSubtotal()
    {
        return PrecoUnitario * Quantidade;
    }
}