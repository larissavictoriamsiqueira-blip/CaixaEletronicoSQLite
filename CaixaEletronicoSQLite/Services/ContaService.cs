
using CaixaEletronicoSQLite.Models;
using Microsoft.Data.Sqlite;


namespace CaixaEletronicoSQLite.Services
{
    public class ContaService
    {
        private SqliteConnection AbrirConexao()
        {
            var connection = new SqliteConnection("Data Source=caixa.db");
            connection.Open();
            return connection;
        }

        private void RegistrarTransacao(
            SqliteConnection connection,
            int numeroConta,
            string tipo,
            decimal valor,
            int? contaOrigem = null,
            int? contaDestino = null)

        {
            string sql = @"
            INSERT INTO Transacoes
            (NumeroConta, Tipo, Valor, Data, ContaOrigem, ContaDestino)
            VALUES
            (@NumeroConta, @Tipo, @Valor, @Data, @ContaOrigem, @ContaDestino);
            ";

            var command = new SqliteCommand(sql, connection);

            command.Parameters.AddWithValue("@NumeroConta", numeroConta);
            command.Parameters.AddWithValue("@Tipo", tipo);
            command.Parameters.AddWithValue("@Valor", valor);
            command.Parameters.AddWithValue("@Data", DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));

            command.Parameters.AddWithValue("@ContaOrigem",
                contaOrigem.HasValue ? contaOrigem.Value : DBNull.Value);

            command.Parameters.AddWithValue("@ContaDestino",
                contaDestino.HasValue ? contaDestino.Value : DBNull.Value);

            command.ExecuteNonQuery();
        }

        private void ExibirTitulo(string titulo)
        {
            Console.Clear();

            Console.WriteLine("==================================================");
            Console.WriteLine($"              {titulo}");
            Console.WriteLine("==================================================");
            Console.WriteLine();
        }

        private Conta? BuscarConta(SqliteConnection connection, int numero)
        {
            string sql = @"
            SELECT Numero, Titular, Saldo
            FROM Contas
            Where Numero = @Numero;
            ";

            var command = new SqliteCommand(sql, connection);
            command.Parameters.AddWithValue("@Numero", numero);

            using var reader = command.ExecuteReader();

            if (!reader.Read())
                return null;

            return new Conta
            {
                Numero = reader.GetInt32(0),
                Titular = reader.GetString(1),
                Saldo = reader.GetDecimal(2)
            };
        }

        private int LerInteiro(string mensagem)
        {
            int numero;

            Console.Write(mensagem);

            while (!int.TryParse(Console.ReadLine(), out numero))
            {
                Console.Write("Valor inválido. Digite novamente: ");
            }

            return numero;
        }

        private decimal LerDecimal(string mensagem)
        {
            decimal valor;

            Console.Write(mensagem);

            while (!decimal.TryParse(Console.ReadLine(), out valor))
            {
                Console.Write("Valor inválido. Digite novamente: ");
            }

            return valor;
        }

        private string LerTexto(string mensagem)
        {
            string? texto;

            do
            {
                Console.Write(mensagem);
                texto = Console.ReadLine()?.Trim();

                if (string.IsNullOrWhiteSpace(texto))
                {
                    Console.WriteLine("O campo não pode ficar vazio.");
                }

            } while (string.IsNullOrWhiteSpace(texto));

            return texto;
        }
        private void ExibirContaNaoEncontrada()
        {
            Console.WriteLine("Conta não encontrada.");
            Console.WriteLine("Verifique o número informado.");
        }

        public void CriarConta()
        {

            ExibirTitulo("CRIAR CONTA");

            string titular = LerTexto("Nome do titular: ");

            using var connection = AbrirConexao();

            string sqlNumero = @"
            SELECT MAX(Numero)
            From Contas;
            ";

            var commandnumero = new SqliteCommand(sqlNumero, connection);

            var resultado = commandnumero.ExecuteScalar();

            int numero;

            if (resultado == DBNull.Value || resultado == null)
            {
                numero = 1001;
            }

            else
            {
                numero = Convert.ToInt32(resultado) + 1;
            }


            Conta conta = new Conta
            {
                Numero = numero,
                Titular = titular,
                Saldo = 0

            };

           
            string sql = @"
            INSERT INTO Contas (Numero, Titular, Saldo)
            VALUES (@Numero, @Titular, @Saldo)";

            var command = new SqliteCommand(sql, connection);
            

            command.Parameters.AddWithValue("@Numero", conta.Numero);
            command.Parameters.AddWithValue("@Titular", conta.Titular);
            command.Parameters.AddWithValue("@Saldo", conta.Saldo);

            command.ExecuteNonQuery();


            Console.WriteLine("Conta criada com sucesso!");
            Console.WriteLine();
            Console.WriteLine($"Número da conta : {conta.Numero}");
            Console.WriteLine($"Titular         : {conta.Titular}");
            Console.WriteLine($"Saldo inicial   : R$ {conta.Saldo:F2}");

        }

        public void ConsultarSaldo()
        {
            ExibirTitulo("CONSULTA DE SALDO");

            int numero = LerInteiro("Digite o número da conta: ");

            using var connection = AbrirConexao();

            Conta? conta = BuscarConta(connection, numero);

            if (conta == null)
            {
                ExibirContaNaoEncontrada();
                return;
            }

            Console.WriteLine("Informações da conta");
            Console.WriteLine();

            Console.WriteLine($"Conta   : {conta.Numero}");
            Console.WriteLine($"Titular : {conta.Titular}");
            Console.WriteLine($"Saldo   : R$ {conta.Saldo:F2}");
        }

        public void Depositar()
        {
            ExibirTitulo("DEPÓSITO");

            int numero = LerInteiro("Digite o número da conta: ");

            decimal valor = LerDecimal("Digite o valor do depósito: R$ "); 

            if (valor <= 0)
            {
                Console.WriteLine("O valor de depósito deve ser maior que zero.");
                return;

            }

            using var connection = AbrirConexao();

            string sql = @"
            UPDATE Contas
            SET Saldo = Saldo + @Valor
            WHERE Numero = @Numero;
            ";

            var command = new SqliteCommand(sql, connection);

            command.Parameters.AddWithValue("@Valor", valor);
            command.Parameters.AddWithValue("@Numero", numero);

            int linhasAfetadas = command.ExecuteNonQuery();

            if (linhasAfetadas == 0)
            {
                ExibirContaNaoEncontrada();
                return;
            }
            else
            {
                RegistrarTransacao(
                    connection,
                    numero,
                    "Depósito",
                    valor
                );

                Conta? conta = BuscarConta(connection, numero);

                Console.WriteLine("Depósito realizado com sucesso!");
                Console.WriteLine();

                Console.WriteLine($"Número da conta : {conta!.Numero}");
                Console.WriteLine($"Titular         : {conta.Titular}");
                Console.WriteLine($"Valor depositado: R$ {valor:F2}");
                Console.WriteLine($"Saldo atual     : R$ {conta.Saldo:F2}");
            }


        }

        public void Sacar()
        {
            ExibirTitulo("SAQUE");

            int numero = LerInteiro("Digite o número da conta: ");

            decimal valor = LerDecimal("Digite o valor do saque: R$ ");

            if (valor <= 0)
            {
                Console.WriteLine("O valor do saque deve ser maior que zero.");
                return;
            }

            using var connection = AbrirConexao();

            string sqlConsulta = @"
            SELECT Saldo
            FROM Contas
            WHERE Numero = @Numero;
            ";

            var commandConsulta = new SqliteCommand(sqlConsulta, connection);

            commandConsulta.Parameters.AddWithValue("@Numero", numero);
            
            var resultado = commandConsulta.ExecuteScalar();

            if (resultado == null)
            {
                ExibirContaNaoEncontrada();
                return;
            }

            decimal saldoAtual = Convert.ToDecimal(resultado);

            if (saldoAtual < valor)
            {
                Console.WriteLine("Operação não realizada.");
                Console.WriteLine("Saldo insuficiente para realizar o saque.");
                return;
            }

            string sqlUpdate = @"
            UPDATE Contas
            SET Saldo = Saldo - @Valor
            Where Numero = @Numero; 
            ";

            var commandUpdate = new SqliteCommand(sqlUpdate, connection);

            commandUpdate.Parameters.AddWithValue("@Valor", valor);
            commandUpdate.Parameters.AddWithValue("@Numero", numero);

            commandUpdate.ExecuteNonQuery();

            RegistrarTransacao(
            connection,
            numero,
            "Saque",
            valor
            );


            Conta? conta = BuscarConta(connection, numero);
           
            if (conta != null)
            {
                Console.WriteLine("Saque realizado com sucesso!");
                Console.WriteLine();

                Console.WriteLine($"Número da conta : {conta.Numero}");
                Console.WriteLine($"Titular         : {conta.Titular}");
                Console.WriteLine($"Valor sacado    : R$ {valor:F2}");
                Console.WriteLine($"Saldo atual     : R$ {conta.Saldo:F2}");
            }

        }

        public void Transferir()
        {
            ExibirTitulo("TRANSFERÊNCIA");

            int origem = LerInteiro("Conta de origem: ");

            int destino = LerInteiro("Conta de destino: ");

            decimal valor = LerDecimal("Valor da transferência: R$ ");

            if (valor <= 0)
            {
                Console.WriteLine("O valor de transferência deve ser maior que zero.");
                return;
            }

            if (origem == destino)
            {
                Console.WriteLine("Não é possível transferir para a mesma conta.");
                return;
            }

            using var connection = AbrirConexao();

            string sqlConsulta = @"
            SELECT Saldo
            FROM Contas
            WHERE Numero = @Numero; 
            ";

            var commandConsulta = new SqliteCommand(sqlConsulta, connection);

            commandConsulta.Parameters.AddWithValue("@Numero", origem);

            var resultado = commandConsulta.ExecuteScalar();


            if (resultado == null)
            {
                ExibirContaNaoEncontrada();
                return;
            }

            decimal saldoOrigem = Convert.ToDecimal(resultado);

            if (saldoOrigem < valor)
            {
                Console.WriteLine("Saldo insuficiente.");
                Console.WriteLine("Saldo insuficiente para concluir a transferência.");
                return;
            }

            var commandDestino = new SqliteCommand(sqlConsulta, connection);

            commandDestino.Parameters.AddWithValue("@Numero", destino);

            var resultadoDestino = commandDestino.ExecuteScalar();

            if (resultadoDestino == null)
            {
                ExibirContaNaoEncontrada();
                return;
            }

            string sqlDebitar = @"
            UPDATE Contas
            SET Saldo = Saldo - @Valor
            Where Numero = @Numero;
            ";

            var commandDebitar = new SqliteCommand(sqlDebitar, connection);

            commandDebitar.Parameters.AddWithValue("@Valor", valor);
            commandDebitar.Parameters.AddWithValue("@Numero", origem);

            commandDebitar.ExecuteNonQuery();

            string sqlCreditar = @"
            UPDATE Contas
            SET Saldo = Saldo +@Valor
            Where Numero = @Numero;
            ";

            var commandCreditar = new SqliteCommand(sqlCreditar, connection);

            commandCreditar.Parameters.AddWithValue("@Valor", valor);
            commandCreditar.Parameters.AddWithValue("@Numero", destino);

            commandCreditar.ExecuteNonQuery();

            Conta? contaOrigem = BuscarConta(connection, origem);
            Conta? contaDestino = BuscarConta(connection, destino);

            RegistrarTransacao(
                connection,
                origem,
                "Transferência Enviada",
                valor,
                origem,
                destino
                );

            RegistrarTransacao(
                connection,
                destino,
                "Transferência Recebida",
                valor,
                origem,
                destino
                );

            if (contaOrigem != null && contaDestino != null)

            {
                Console.WriteLine("Transferência realizada com sucesso!");
                Console.WriteLine();

                Console.WriteLine($"Origem  : {contaOrigem.Numero} - {contaOrigem.Titular}");
                Console.WriteLine($"Destino : {contaDestino.Numero} - {contaDestino.Titular}");
                Console.WriteLine($"Valor   : R$ {valor:F2}");
            }
        }

        public void Extrato()
        {
            ExibirTitulo("EXTRATO");

            int numero = LerInteiro("Digite o número da conta: ");

            using var connection = AbrirConexao();

            Conta? conta = BuscarConta(connection, numero);

            if (conta == null)
            {
                ExibirContaNaoEncontrada();
                return;
            }

            string sql = @"
            SELECT
             T.Tipo,
             T.Valor,
             T.Data,
             T.ContaOrigem,
             T.ContaDestino,

             O.Titular AS NomeOrigem,
             D.Titular AS NomeDestino

             FROM Transacoes T

             LEFT JOIN Contas O
             ON T.ContaOrigem = O.Numero

             LEFT JOIN Contas D
             ON T.ContaDestino = D.Numero

             WHERE T.NumeroConta = @NumeroConta

             ORDER BY T.Id;
             ";

            var command = new SqliteCommand(sql, connection);

            command.Parameters.AddWithValue("@NumeroConta", numero);

            using var reader = command.ExecuteReader();

            bool encontrouMovimentacao = false;

            Console.WriteLine("Movimentações da conta");
            Console.WriteLine();

            Console.WriteLine($"Conta   : {conta.Numero}");
            Console.WriteLine($"Titular : {conta.Titular}");

            Console.WriteLine();

            while (reader.Read())
            {
                encontrouMovimentacao = true;

                string tipo = 
                    reader.GetString(0);
                decimal valor = 
                    reader.GetDecimal(1);
                string data = 
                    reader.GetString(2);
                int? contaOrigem = 
                    reader.IsDBNull(3) ? null : reader.GetInt32(3);
                int? contaDestino= 
                    reader.IsDBNull(4) ? null : reader.GetInt32(4);
                string? nomeOrigem = 
                    reader.IsDBNull(5) ? null : reader.GetString(5);
                string? nomeDestino =
                    reader.IsDBNull(6) ? null : reader.GetString(6);

                if (tipo == "Transferência Enviada")
                {
                    Console.WriteLine($"Data     : {data}");
                    Console.WriteLine($"Operação : {tipo}");

                    if (contaDestino != null)
                    {
                        Console.WriteLine($"Para     : {contaDestino} - {nomeDestino}");
                    }

                    Console.WriteLine($"Valor    : R$ {valor:F2}");
                    Console.WriteLine("----------------------------------------");
                }

                else if (tipo == "Transferência Recebida")
                {
                    Console.WriteLine($"Data     : {data}");
                    Console.WriteLine($"Operação : {tipo}");

                    if (contaOrigem != null)
                    {
                        Console.WriteLine($"De       : {contaOrigem} - {nomeOrigem}");
                    }

                    Console.WriteLine($"Valor    : R$ {valor:F2}");
                    Console.WriteLine("----------------------------------------");
                }

                else
                {
                    Console.WriteLine($"Data     : {data}");
                    Console.WriteLine($"Operação : {tipo}");
                    Console.WriteLine($"Valor    : R$ {valor:F2}");
                    Console.WriteLine("----------------------------------------");
                }
            }

            if (!encontrouMovimentacao)
            {
                Console.WriteLine("Nenhuma movimentação encontrada para esta conta.");
            }

            Console.WriteLine();
            Console.WriteLine("----------------------------------------");
            Console.WriteLine("Fim do extrato.");
        }
    }
}
