using Dapper;
using System.Security.Cryptography;
using System.Text;
using TestCntroller.Abstractions.Providers;
using TestCntroller.Models;

namespace TestCntroller.Providers
{
    public class MySqlUserProvider : IUserProvider
    {
        private readonly MySqlDbConnectionProvider _dbConnection;
        private List<User> _usersCache = new();

        public MySqlUserProvider(MySqlDbConnectionProvider dbConnection)
        {
            _dbConnection = dbConnection;
        }

        #region SqlQueries
        const string sqlLogin = @"
SELECT 
    id AS Id,
    name AS Username,
    password AS PasswordHash,
    role AS Role,
    create_date AS CreatedAt
FROM users
WHERE name = @Username AND password = @PasswordHash";

        const string sqlRegister = @"
        INSERT INTO users (name, password, role, create_date)
        VALUES (@Username, @PasswordHash, 'User', @CreatedAt);
        SELECT LAST_INSERT_ID();";

        const string sqlLoadModels = @"
        SELECT 
            id AS Id,
            name AS Username,
            password AS PasswordHash,
            role AS Role,
            create_date AS CreatedAt
        FROM users";
        #endregion

        // Завантаження всіх користувачів з бази
        private async Task LoadAllUsers()
        {
            await _dbConnection.OpenAsync();

            await using var connection = _dbConnection.GetRawConnection();

            var users = await connection.QueryAsync<User>(sqlLoadModels);

            _usersCache = users.ToList();
        }

        private string HashPassword(string password)
        {
            using var md5 = MD5.Create();
            byte[] bytes = Encoding.UTF8.GetBytes(password);
            byte[] hash = md5.ComputeHash(bytes);
            return BitConverter.ToString(hash).Replace("-", "");
        }

        // Реєстрація
        public bool Register(string username, string password)
        {
        //    if (_usersCache.Any(u => u.Username == username))
        //        return false;

        //    var passwordHash = HashPassword(password);
        //    var createdAt = DateTime.UtcNow;

        //    var sql = @"
        //INSERT INTO `users` (`name`, `password`, `role`, `create_date`) 
        //VALUES (@Username, @PasswordHash, 'user', @CreatedAt);";

            //var newId = _dbConnection 
            //    .GetRawConnection().QueryAsync<int>(sql, new //що повертається
            //    {
            //        Username = username,
            //        PasswordHash = passwordHash,
            //        CreatedAt = createdAt
            //    }).Result.SingleOrDefault();
            ////.QuerySingle<int>(sql, new
            ////{
            ////    Username = username,
            ////    PasswordHash = passwordHash,
            ////    CreatedAt = createdAt
            ////});
            //var newId = _dbConnection.GetRawConnection();


            //if (newId > 0)
            //{
            //    var user = new User
            //    {
            //        Id = newId,
            //        Username = username,
            //        PasswordHash = passwordHash,
            //        CreatedAt = createdAt
            //    };

            //    _usersCache.Add(user);
            //    return true;
            //}

            return false;
        }

        public async Task<bool> RegisterAsync(string username, string password)
        {
            var passwordHash = HashPassword(password);
            var createdAt = DateTime.UtcNow;

            await using var connection = _dbConnection.GetRawConnection();
            //await connection.OpenAsync();

            try
            {
                var newId = await connection.QuerySingleAsync<int>(sqlRegister, new
                {
                    Username = username,
                    PasswordHash = passwordHash,
                    CreatedAt = createdAt
                });

                if (newId > 0)
                {
                    _usersCache.Add(new User
                    {
                        Id = newId,
                        Username = username,
                        PasswordHash = passwordHash,
                        CreatedAt = createdAt
                    });

                    return true;
                }

                return false;
            }
            catch
            {
                return false;
            }
        }


        // Логін
        public User? Login(string username, string password)
        {
            return _usersCache.FirstOrDefault(u => u.Username == username && u.PasswordHash == HashPassword(password));
        }

        public async Task<User?> LoginAsync(string username, string password)
        {
            var passwordHash = HashPassword(password);

            await using var connection = _dbConnection.GetRawConnection();

            return await connection.QueryFirstOrDefaultAsync<User>(sqlLogin, new
            {
                Username = username,
                PasswordHash = passwordHash
            });
        }

        async Task IHostedService.StartAsync(CancellationToken cancellationToken)
        {
            await LoadAllUsers();
        }

        Task IHostedService.StopAsync(CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
