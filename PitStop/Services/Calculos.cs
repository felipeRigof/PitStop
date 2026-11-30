using Pitstop.Models;

namespace Pitstop.Services;

public static class Calculos
{
    public static int KmRodado(IEnumerable<Manutencao> registros, int kmAtual)
    {
        var kms = registros.Where(r => r.Km > 0).Select(r => r.Km).ToList();
        if (kms.Count == 0) return 0;

        var rodado = kmAtual - kms.Min();
        return rodado > 0 ? rodado : 0;
    }

    public static decimal? CustoPorKm(IEnumerable<Manutencao> registros, int kmAtual)
    {
        var lista = registros.ToList();
        var rodado = KmRodado(lista, kmAtual);
        if (rodado <= 0) return null;

        return lista.Sum(r => r.Custo) / rodado;
    }

    public static string FormatarCustoPorKm(decimal? valor)
    {
        return valor is null ? "—" : $"R$ {valor.Value:N2}/km";
    }

    public static string SituacaoLembrete(Lembrete lembrete, int kmAtual)
    {
        if (!lembrete.Ativo) return "Inativo";

        var restante = lembrete.KmAlvo - kmAtual;
        if (restante <= 0) return "Vencido";
        if (restante <= 500) return $"Próximo ({restante:N0} km)";
        return $"Em dia ({restante:N0} km)";
    }
}
