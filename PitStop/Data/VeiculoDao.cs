using Pitstop.Models;

namespace Pitstop.Data;

public class VeiculoDao
{
    private readonly BancoDados _banco;

    public VeiculoDao(BancoDados banco)
    {
        _banco = banco;
    }

    public async Task<List<Veiculo>> ListarAsync()
    {
        var conexao = await _banco.ObterAsync();
        return await conexao.Table<Veiculo>().OrderBy(v => v.Nome).ToListAsync();
    }

    public async Task<Veiculo?> BuscarAsync(int id)
    {
        var conexao = await _banco.ObterAsync();
        return await conexao.Table<Veiculo>().Where(v => v.Id == id).FirstOrDefaultAsync();
    }

    public async Task SalvarAsync(Veiculo veiculo)
    {
        var conexao = await _banco.ObterAsync();
        if (veiculo.Id == 0)
            await conexao.InsertAsync(veiculo);
        else
            await conexao.UpdateAsync(veiculo);
    }

    public async Task ExcluirAsync(Veiculo veiculo)
    {
        var conexao = await _banco.ObterAsync();
        await conexao.DeleteAsync(veiculo);
    }
}
