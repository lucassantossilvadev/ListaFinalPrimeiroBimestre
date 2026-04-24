public class Pagamento
{
    private int _parcelas;

    public string FormaPagamento { get; set; }

    public int Parcelas
    {
        get { return _parcelas; }
        set
        {
            if (value < 1)
                throw new ArgumentException("Parcelas devem ser >= 1.");
            _parcelas = value;
        }
    }

    public Pagamento(string formaPagamento, int parcelas)
    {
        FormaPagamento = formaPagamento;
        Parcelas = parcelas;
    }

    public void ExibirDados()
    {
        Console.WriteLine($"Pagamento: {FormaPagamento} | Parcelas: {Parcelas}x");
    }

    public bool ValidarPagamento()
    {
        return !string.IsNullOrEmpty(FormaPagamento) && Parcelas >= 1;
    }


    public double CalcularAcrescimo(double valorBase)
    {
        if (Parcelas <= 1) return valorBase;
        double juros = 0.02 * (Parcelas - 1);
        return valorBase * (1 + juros);
    }
}