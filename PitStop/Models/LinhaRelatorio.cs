namespace Pitstop.Models;

public class LinhaRelatorio
{
    public string Veiculo { get; set; } = string.Empty;
    public int Registros { get; set; }
    public decimal Total { get; set; }
    public int KmRodado { get; set; }
    public string CustoPorKm { get; set; } = string.Empty;
}
