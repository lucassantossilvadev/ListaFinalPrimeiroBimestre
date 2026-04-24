public class Entrega
{
    private double _distanciaKm;

    public string Endereco { get; set; }
    public string TipoEntrega { get; set; }

    public double DistanciaKm
    {
        get { return _distanciaKm; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Distância não pode ser negativa.");
            _distanciaKm = value;
        }
    }

    public Entrega(string endereco, double distanciaKm, string tipoEntrega)
    {
        Endereco = endereco;
        DistanciaKm = distanciaKm;
        TipoEntrega = tipoEntrega;
    }

    public void ExibirDados()
    {
        Console.WriteLine($"Entrega: {Endereco} | Distância: {DistanciaKm}km | Tipo: {TipoEntrega}");
    }

   
    public double CalcularTaxaEntrega()
    {
        return DistanciaKm * 2.0;
    }
}