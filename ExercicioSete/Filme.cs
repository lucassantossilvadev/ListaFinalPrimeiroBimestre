public class Filme
{
    private string _nome;
    private string _genero;
    private int _duracao;
    private int _classificacao;

    public string Nome
    {
        get { return _nome; }
        set
        {
            if (string.IsNullOrEmpty(value))
                _nome = "Nome inválido";
            else
                _nome = value;
        }
    }

    public string Genero
    {
        get { return _genero; }
        set
        {
            if (string.IsNullOrEmpty(value))
                _genero = "Gênero inválido";
            else
                _genero = value;
        }
    }

    public int Duracao
    {
        get { return _duracao; }
        set
        {
            if (value <= 0)
                _duracao = 0;
            else
                _duracao = value;
        }
    }

    public int Classificacao
    {
        get { return _classificacao; }
        set
        {
            if (value < 0)
                _classificacao = 0;
            else
                _classificacao = value;
        }
    }


    public Filme(string nome, string genero, int duracao, int classificacao)
    {
        Nome = nome;
        Genero = genero;
        Duracao = duracao;
        Classificacao = classificacao;
    }


    public void ExibirResumo()
    {
        Console.WriteLine("=============================");
        Console.WriteLine($"Filme:          {Nome}");
        Console.WriteLine($"Gênero:         {Genero}");
        Console.WriteLine($"Duração:        {Duracao} minutos");
        Console.WriteLine($"Classificação:  {Classificacao} anos");
        Console.WriteLine("=============================");
    }


    public bool EhPermitido(int idade)
    {
        return idade >= Classificacao;
    }


    public void AlterarDuracao(int novaDuracao)
    {
        if (novaDuracao <= 0)
            Console.WriteLine("Duração inválida. Não foi alterada.");
        else
        {
            Duracao = novaDuracao;
            Console.WriteLine($"Duração alterada para {Duracao} minutos.");
        }
    }
}