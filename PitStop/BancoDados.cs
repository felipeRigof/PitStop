
using SQLite;

namespace PitStop;

public class BancoDados
{
    private readonly SQLiteAsyncConnection conexao;

    public BancoDados()
    {
        string caminho = Path.Combine(
            FileSystem.AppDataDirectory,
            "pitstop.db3");

        conexao = new SQLiteAsyncConnection(caminho);

        conexao.CreateTableAsync<Gasto>().Wait();
        conexao.CreateTableAsync<Veiculo>().Wait();

        System.Diagnostics.Debug.WriteLine(
            $"BANCO PITSTOP: {File.Exists(caminho)} | {caminho}");
    }

    public Task<int> SalvarGasto(Gasto gasto)
    {
        return conexao.InsertAsync(gasto);
    }

    public Task<int> SalvarVeiculo(Veiculo veiculo)
    {
        return conexao.InsertAsync(veiculo);
    }

    public Task<List<Veiculo>> ListarVeiculos()
    {
        return conexao.Table<Veiculo>().ToListAsync();
    }

    public async Task<List<Gasto>> ListarGastosPorVeiculo(int veiculoId)
    {
        return await conexao.Table<Gasto>()
            .Where(g => g.VeiculoId == veiculoId)
            .ToListAsync();
    }

    public Task<int> AtualizarGasto(Gasto gasto)
    {
        return conexao.UpdateAsync(gasto);
    }

    public Task<int> ExcluirGasto(Gasto gasto)
    {
        return conexao.DeleteAsync(gasto);
    }
}