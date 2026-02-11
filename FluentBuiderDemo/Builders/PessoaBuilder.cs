using FluentBuiderDemo.Domain;

namespace FluentBuiderDemo.Builders;

public sealed class PessoaBuilder
{

    private string _nome = "Anônimo";
    private int _idade;
    private string _profissao = "Desconhecida";
    private Endereco _endereco = new("Rua Padrão", 0);
    private readonly List<string> _habilidades = new();

    private PessoaBuilder() { }

    public static PessoaBuilder Create()
    {
        return new PessoaBuilder();
    }

    public PessoaBuilder ComNome(string nome)
    {
        _nome = nome;
        return this;
    }

    public PessoaBuilder ComIdade(int idade)
    {
        _idade = idade;
        return this;
    }

    public PessoaBuilder ComProfissao(string profissao)
    {
        _profissao = profissao;
        return this;
    }

    public PessoaBuilder ComEndereco(string rua, int numero)
    {
        _endereco = new Endereco(rua, numero);
        return this;
    }

    public PessoaBuilder ComHabilidades(params string[] habilidades)
    {
        _habilidades.AddRange(habilidades);
        return this;
    }

    public Pessoa Build()
    {
        if (string.IsNullOrWhiteSpace(_nome))
            throw new InvalidOperationException("Nome é obrigatório.");

        if (_idade <= 0)
            throw new InvalidOperationException("Idade deve ser maior que zero.");

        if (string.IsNullOrWhiteSpace(_profissao))
            throw new InvalidOperationException("Profissão é obrigatória.");

        if (_habilidades.Count == 0)
            throw new InvalidOperationException("Informe ao menos uma habilidade.");

        return new Pessoa(
            _nome,
            _idade,
            _profissao,
            _endereco,
            _habilidades.AsReadOnly()
        );
    }


}

