using FluentBuiderDemo.Builders;

Console.WriteLine("=== Fluent Builder Demo ===");

try
{
    var pessoa = PessoaBuilder.Create()
        .ComNome("João Silva")
        .ComIdade(30)
        .ComProfissao("Desenvolvedor de Software")
        .ComEndereco("Rua das Flores", 123)
        //.ComHabilidades("C#", "ASP.NET Core", "SQL")
        .Build();

        Console.WriteLine();
        Console.WriteLine("Pessoa criada com sucesso:");
        Console.WriteLine($"Nome: {pessoa.Nome}");
        Console.WriteLine($"Idade: {pessoa.Idade}");
        Console.WriteLine($"Profissão: {pessoa.Profissao}");
        Console.WriteLine($"Endereço: {pessoa.Endereco.Rua}, {pessoa.Endereco.Numero}");
        Console.WriteLine($"Habilidades: {string.Join(", ", pessoa.Habilidades)}");
}
catch (InvalidOperationException ex)
{
    Console.WriteLine("Erro ao criar pessoa:");
    Console.WriteLine(ex.Message);
}


Console.WriteLine();
Console.WriteLine("Pressione qualquer tecla para sair...");
Console.ReadKey();
