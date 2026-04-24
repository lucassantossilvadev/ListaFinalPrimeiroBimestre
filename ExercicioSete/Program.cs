
Filme f1 = new Filme("Interestelar", "Ficção Científica", 169, 12);
Filme f2 = new Filme("", "", -30, -5);

f1.ExibirResumo();
f2.ExibirResumo();

Console.WriteLine($"Idade 10 pode assistir Interestelar? {f1.EhPermitido(10)}");
Console.WriteLine($"Idade 15 pode assistir Interestelar? {f1.EhPermitido(15)}");

f2.AlterarDuracao(-10);   
f2.AlterarDuracao(120);   
f2.ExibirResumo();