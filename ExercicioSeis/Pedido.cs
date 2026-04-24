public class Pedido
{
    private Cliente _cliente;
    private Vendedor _vendedor;
    private Produto _produto;
    private Pagamento _pagamento;
    private Entrega _entrega;

    public int Numero { get; }

    public Cliente Cliente
    {
        get { return _cliente; }
        set
        {
            if (value == null)
                throw new ArgumentException("Cliente não pode ser nulo.");
            _cliente = value;
        }
    }

    public Vendedor Vendedor
    {
        get { return _vendedor; }
        set
        {
            if (value == null)
                throw new ArgumentException("Vendedor não pode ser nulo.");
            _vendedor = value;
        }
    }

    public Produto Produto
    {
        get { return _produto; }
        set
        {
            if (value == null)
                throw new ArgumentException("Produto não pode ser nulo.");
            _produto = value;
        }
    }

    public Pagamento Pagamento
    {
        get { return _pagamento; }
        set
        {
            if (value == null)
                throw new ArgumentException("Pagamento não pode ser nulo.");
            _pagamento = value;
        }
    }

    public Entrega Entrega
    {
        get { return _entrega; }
        set
        {
            if (value == null)
                throw new ArgumentException("Entrega não pode ser nula.");
            _entrega = value;
        }
    }

    public Pedido(int numero, Cliente cliente, Vendedor vendedor,
                  Produto produto, Pagamento pagamento, Entrega entrega)
    {
        Numero = numero;
        Cliente = cliente;
        Vendedor = vendedor;
        Produto = produto;
        Pagamento = pagamento;
        Entrega = entrega;
    }


    public double CalcularValorFinal()
    {
        double subtotal = Produto.CalcularSubtotal();
        double comTaxa = subtotal + Entrega.CalcularTaxaEntrega();
        double comAcrescimo = Pagamento.CalcularAcrescimo(comTaxa);
        return comAcrescimo;
    }

    public double CalcularComissaoVendedor()
    {
        return Vendedor.CalcularComissao(CalcularValorFinal());
    }

    public void ExibirResumo()
    {
        Console.WriteLine("===== RESUMO DO PEDIDO =====");
        Console.WriteLine($"Pedido Nº: {Numero}");
        Cliente.ExibirDados();
        Vendedor.ExibirDados();
        Produto.ExibirDados();
        Pagamento.ExibirDados();
        Entrega.ExibirDados();
        Console.WriteLine($"Valor Final: R${CalcularValorFinal():F2}");
        Console.WriteLine($"Comissão do Vendedor: R${CalcularComissaoVendedor():F2}");
        Console.WriteLine("============================");
    }
}