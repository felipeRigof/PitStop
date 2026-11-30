using Pitstop.Models;
using SQLite;

namespace Pitstop.Data;

public class BancoDados
{
    private readonly SemaphoreSlim _trava = new(1, 1);
    private SQLiteAsyncConnection? _conexao;

    public async Task<SQLiteAsyncConnection> ObterAsync()
    {
        if (_conexao is not null) return _conexao;

        await _trava.WaitAsync();
        try
        {
            if (_conexao is null)
            {
                var caminho = Path.Combine(FileSystem.AppDataDirectory, "pitstop_mobile.db3");
                var conexao = new SQLiteAsyncConnection(caminho);
                await conexao.CreateTableAsync<Veiculo>();
                await conexao.CreateTableAsync<Manutencao>();
                await conexao.CreateTableAsync<Lembrete>();
                _conexao = conexao;
            }

            return _conexao!;
        }
        finally
        {
            _trava.Release();
        }
    }
}
