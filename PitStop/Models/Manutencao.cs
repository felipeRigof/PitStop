using SQLite;

namespace Pitstop.Models;

public class Manutencao
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public int VeiculoId { get; set; }
    public string TipoServico { get; set; } = string.Empty;
    public string Categoria { get; set; } = "Preventiva";
    public DateTime Data { get; set; } = DateTime.Today;
    public int Km { get; set; }
    public decimal Custo { get; set; }
    public bool Pago { get; set; }
    public string Observacoes { get; set; } = string.Empty;

    [Ignore]
    public string NomeVeiculo { get; set; } = string.Empty;

    [Ignore]
    public string SituacaoPagamento => Pago ? "Pago" : "A pagar";
}
