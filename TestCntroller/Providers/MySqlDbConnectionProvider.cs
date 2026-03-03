using MySql.Data.MySqlClient;
using System.Threading;
using System.Threading.Tasks;
using TestCntroller.Abstractions.Providers;

namespace TestCntroller.Providers
{
    public class MySqlDbConnectionProvider : IMySqlDbConnection
    {
        private readonly string _connectionString;
        private MySqlConnection? _connection;

        public MySqlDbConnectionProvider(string connectionString)
        {
            _connectionString = connectionString;
        }

        public bool IsOpen => _connection?.State == System.Data.ConnectionState.Open;

        public async Task OpenAsync(CancellationToken ct = default)
        {
            if (_connection == null)
                _connection = new MySqlConnection(_connectionString);

            if (_connection.State != System.Data.ConnectionState.Open)
                await _connection.OpenAsync(ct);
        }

        public async Task CloseAsync(CancellationToken ct = default)
        {
            if (_connection != null && _connection.State == System.Data.ConnectionState.Open)
                await _connection.CloseAsync();
        }

        // Метод для отримання реального MySqlConnection
        public MySqlConnection GetRawConnection()
        {
            if (_connection == null)
                throw new InvalidOperationException("Connection is not open");

            return _connection;
        }
    }
}
