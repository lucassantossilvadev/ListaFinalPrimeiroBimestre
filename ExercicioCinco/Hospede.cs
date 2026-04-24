using System;

namespace ExercicioCinco
{
    public class Hospede
    {
        public string Nome;
        public string Cpf;
        public string Telefone;

        public void ReceberDados()
        {
            Console.WriteLine("--- Cadastro do Hóspede ---");
            Console.Write("Nome: ");
            Nome = Console.ReadLine();
            Console.Write("CPF: ");
            Cpf = Console.ReadLine();
            Console.Write("Telefone: ");
            Telefone = Console.ReadLine();
        }

        public void MostrarDados()
        {
            Console.WriteLine("\n--- Dados do Hóspede ---");
            Console.WriteLine($"Nome: {Nome}");
            Console.WriteLine($"CPF: {Cpf}");
            Console.WriteLine($"Telefone: {Telefone}");
        }

        
        public void AtualizarTelefone(string novoTelefone)
        {
            Telefone = novoTelefone;
            Console.WriteLine("Telefone atualizado com sucesso!");
        }
    }
}