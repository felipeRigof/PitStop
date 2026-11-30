using SQLite;

namespace Pitstop.Models;

public class Lembrete
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public int VeiculoId { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public int KmAlvo { get; set; }
    public bool Ativo { get; set; } = true;

    [Ignore]
    public string NomeVeiculo { get; set; } = string.Empty;

    [Ignore]
    public string Situacao { get; set; } = string.Empty;
}
