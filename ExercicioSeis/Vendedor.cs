public class Vendedor
{
    private string _nome;
    private double _percentualComissao;

    public string Nome
    {
        get { return _nome; }
        set
        {
            _nome = value;

        }
    }


    public string Matricula
    {
        get { return _nome + "10"; }
    }

    public double PercentualComissao
    {
        get { return _percentualComissao; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Comissão não pode ser negativa.");
            _percentualComissao = value;
        }
    }

    public Vendedor(string nome, double percentualComissao)
    {
        Nome = nome;
        PercentualComissao = percentualComissao;
    }

    public void ExibirDados()
    {
        Console.WriteLine($"Vendedor: {Nome} | Matrícula: {Matricula} | Comissão: {PercentualComissao}%");
    }


    public double CalcularComissao(double valorPedido)
    {
        return valorPedido * (PercentualComissao / 100);
    }
}