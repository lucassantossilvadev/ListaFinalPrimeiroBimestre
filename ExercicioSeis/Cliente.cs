public class Cliente
{
    public string Nome { get; set; }
    public string Cpf { get; set; }
    public string Cidade { get; set; }

    public Cliente(string nome, string cpf, string cidade)
    {
        Nome = nome;
        Cpf = cpf;
        Cidade = cidade;
    }

    public void ExibirDados()
    {
        Console.WriteLine($"Nome: {Nome}");
        Console.WriteLine($"CPF: {Cpf}");
        Console.WriteLine($"Cidade: {Cidade}");
    }

    public void RetornarApresentacao()
    {
        Console.WriteLine($"Olá, meu nome é {Nome}, meu CPF é {Cpf} e eu moro em {Cidade}.");
    }


}

