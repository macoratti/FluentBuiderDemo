namespace FluentBuiderDemo.Domain;

public record Pessoa(
    string Nome,
    int Idade,
    string Profissao,
    Endereco Endereco,
    IReadOnlyList<string> Habilidades
);
