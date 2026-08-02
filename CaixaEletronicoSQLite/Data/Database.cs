using Microsoft.Data.Sqlite;

namespace CaixaEletronicoSQLite.Data
{
    public class Database
    {
        private readonly string connectionString = "Data Source=caixa.db";

        public void CriarBanco()
        {
            using var connection = new SqliteConnection(connectionString);

            connection.Open();

            string sql = @"
            CREATE TABLE IF NOT EXISTS Contas
            (
                Numero INTEGER PRIMARY KEY,
                Titular TEXT NOT NULL,
                Saldo REAL NOT NULL
            );";

            var command = new SqliteCommand(sql, connection);
            command.ExecuteNonQuery();

            string sqlTransacoes = @"

             CREATE TABLE IF NOT EXISTS Transacoes
             (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                NumeroConta INTEGER NOT NULL,
                Tipo TEXT NOT NULL,
                Valor REAL NOT NULL,
                Data TEXT NOT NULL,
                ContaOrigem INTEGER,
                ContaDestino INTEGER
             );";

            var commandTransacoes = new SqliteCommand(sqlTransacoes, connection);
            commandTransacoes.ExecuteNonQuery();
        }
    }
}
