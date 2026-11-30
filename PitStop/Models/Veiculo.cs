using SQLite;

namespace Pitstop.Models;

public class Veiculo
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Nome { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public string Placa { get; set; } = string.Empty;
    public int Ano { get; set; }
    public int KmAtual { get; set; }
    public string FotoCaminho { get; set; } = string.Empty;
    public bool Ativo { get; set; } = true;

    [Ignore]
    public string FotoExibicao => string.IsNullOrWhiteSpace(FotoCaminho) ? "pitstop_logo.png" : FotoCaminho;

    [Ignore]
    public string Resumo => $"{Modelo} • {Placa}";

    [Ignore]
    public string StatusTexto => Ativo ? "Ativo" : "Inativo";
}
