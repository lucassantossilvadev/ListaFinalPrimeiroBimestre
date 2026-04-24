ReservaHotel r1 = new ReservaHotel("Carlos", 12);
ReservaHotel r2 = new ReservaHotel("", -8, 0, -300);

Console.WriteLine("\n=== Reservas iniciais ===");
r1.ExibirReserva();
r2.ExibirReserva();

Console.WriteLine($"Total r1: R$ {r1.CalcularTotal():F2}");
Console.WriteLine($"Total r2: R$ {r2.CalcularTotal():F2}");

Console.WriteLine("\n=== Após adicionar 2 diárias em r1 ===");
r1.AdicionarDiarias(2);
r1.ExibirReserva();

Console.WriteLine("--- Tentativa de adicionar diárias inválidas ---");
r1.AdicionarDiarias(-5);

Console.WriteLine("\n=== Cancelando r2 ===");
r2.CancelarReserva();
r2.ExibirReserva();

Console.WriteLine("=== Reativando r2 ===");
r2.ReativarReserva();
r2.ExibirReserva();
