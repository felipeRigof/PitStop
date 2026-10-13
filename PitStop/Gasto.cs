
using SQLite;

namespace PitStop;

public class Gasto
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Descricao { get; set; } = string.Empty;

    public string Categoria { get; set; } = string.Empty;

    public decimal Valor { get; set; }

    public int Quilometragem { get; set; }

    public DateTime Data { get; set; }
    public int VeiculoId { get; set; }
}