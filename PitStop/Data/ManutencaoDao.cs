using Pitstop.Models;

namespace Pitstop.Data;

public class ManutencaoDao
{
    private readonly BancoDados _banco;

    public ManutencaoDao(BancoDados banco)
    {
        _banco = banco;
    }

    public async Task<List<Manutencao>> ListarAsync()
    {
        var conexao = await _banco.ObterAsync();
        return await conexao.Table<Manutencao>().OrderByDescending(m => m.Data).ToListAsync();
    }

    public async Task<List<Manutencao>> ListarPorVeiculoAsync(int veiculoId)
    {
        var conexao = await _banco.ObterAsync();
        return await conexao.Table<Manutencao>()
            .Where(m => m.VeiculoId == veiculoId)
            .OrderByDescending(m => m.Data)
            .ToListAsync();
    }

    public async Task SalvarAsync(Manutencao manutencao)
    {
        var conexao = await _banco.ObterAsync();
        if (manutencao.Id == 0)
            await conexao.InsertAsync(manutencao);
        else
            await conexao.UpdateAsync(manutencao);
    }

    public async Task ExcluirAsync(Manutencao manutencao)
    {
        var conexao = await _banco.ObterAsync();
        await conexao.DeleteAsync(manutencao);
    }

    public async Task ExcluirPorVeiculoAsync(int veiculoId)
    {
        var conexao = await _banco.ObterAsync();
        await conexao.Table<Manutencao>().DeleteAsync(m => m.VeiculoId == veiculoId);
    }
}
