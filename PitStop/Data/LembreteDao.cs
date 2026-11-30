using Pitstop.Models;

namespace Pitstop.Data;

public class LembreteDao
{
    private readonly BancoDados _banco;

    public LembreteDao(BancoDados banco)
    {
        _banco = banco;
    }

    public async Task<List<Lembrete>> ListarAsync()
    {
        var conexao = await _banco.ObterAsync();
        return await conexao.Table<Lembrete>().OrderBy(l => l.KmAlvo).ToListAsync();
    }

    public async Task<List<Lembrete>> ListarPorVeiculoAsync(int veiculoId)
    {
        var conexao = await _banco.ObterAsync();
        return await conexao.Table<Lembrete>()
            .Where(l => l.VeiculoId == veiculoId)
            .OrderBy(l => l.KmAlvo)
            .ToListAsync();
    }

    public async Task SalvarAsync(Lembrete lembrete)
    {
        var conexao = await _banco.ObterAsync();
        if (lembrete.Id == 0)
            await conexao.InsertAsync(lembrete);
        else
            await conexao.UpdateAsync(lembrete);
    }

    public async Task ExcluirAsync(Lembrete lembrete)
    {
        var conexao = await _banco.ObterAsync();
        await conexao.DeleteAsync(lembrete);
    }

    public async Task ExcluirPorVeiculoAsync(int veiculoId)
    {
        var conexao = await _banco.ObterAsync();
        await conexao.Table<Lembrete>().DeleteAsync(l => l.VeiculoId == veiculoId);
    }
}
