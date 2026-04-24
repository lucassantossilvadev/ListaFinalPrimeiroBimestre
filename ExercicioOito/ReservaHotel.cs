public class ReservaHotel
{
    public string NomeHospede { get; private set; }
    public int NumeroQuarto { get; private set; }
    public int QuantidadeDiarias { get; private set; }
    public double ValorDiaria { get; private set; }
    public string Status { get; private set; }

   
    public ReservaHotel(string nomeHospede, int numeroQuarto)
    {
        NomeHospede = string.IsNullOrWhiteSpace(nomeHospede) ? "Hóspede não informado" : nomeHospede;
        NumeroQuarto = numeroQuarto <= 0 ? 1 : numeroQuarto;
        QuantidadeDiarias = 1;
        ValorDiaria = 50.0;
        Status = "Ativa";
    }

    
    public ReservaHotel(string nomeHospede, int numeroQuarto, int quantidadeDiarias, double valorDiaria)
    {
        NomeHospede = string.IsNullOrWhiteSpace(nomeHospede) ? "Hóspede não informado" : nomeHospede;
        NumeroQuarto = numeroQuarto <= 0 ? 1 : numeroQuarto;
        QuantidadeDiarias = quantidadeDiarias <= 0 ? 1 : quantidadeDiarias;
        ValorDiaria = valorDiaria <= 0 ? 50.0 : valorDiaria;
        Status = "Ativa";
    }

    
    public double CalcularTotal()
    {
        return QuantidadeDiarias * ValorDiaria;
    }

    public void ExibirReserva()
    {
        Console.WriteLine("=============================");
        Console.WriteLine($"  Hóspede : {NomeHospede}");
        Console.WriteLine($"  Quarto  : {NumeroQuarto}");
        Console.WriteLine($"  Diárias : {QuantidadeDiarias}");
        Console.WriteLine($"  Vl/Diária: R$ {ValorDiaria:F2}");
        Console.WriteLine($"  Total   : R$ {CalcularTotal():F2}");
        Console.WriteLine($"  Status  : {Status}");
        Console.WriteLine("=============================");
    }

    
    public void AdicionarDiarias(int quantidade)
    {
        if (quantidade > 0)
            QuantidadeDiarias += quantidade;
        else
            Console.WriteLine("Quantidade inválida. Nenhuma diária foi adicionada.");
    }

   
    public void CancelarReserva()
    {
        Status = "Cancelada";
        Console.WriteLine($"Reserva do quarto {NumeroQuarto} cancelada.");
    }

    
    public void ReativarReserva()
    {
        Status = "Ativa";
        Console.WriteLine($"Reserva do quarto {NumeroQuarto} reativada.");
    }
}
