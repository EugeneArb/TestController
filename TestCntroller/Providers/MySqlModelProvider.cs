using Dapper;
using System.Collections.Concurrent;
using TestCntroller.Abstractions.Providers;
using TestCntroller.Models;

namespace TestCntroller.Providers
{
    public class MySqlModelProvider : IModelProvider
    {
        //private static readonly ConcurrentDictionary<string, ModelInfo> _items = new()
        //{
        //    ["1"] = new ModelInfo
        //    {
        //        Id = "1",
        //        Title = "Рекс",
        //        Notes = "Німецька вівчарка",
        //        CreatedAt = DateTimeOffset.UtcNow
        //    },
        //    ["2"] = new ModelInfo
        //    {
        //        Id = "2",
        //        Title = "Байрактар",
        //        Notes = "Золотистий ретривер",
        //        CreatedAt = DateTimeOffset.UtcNow
        //    },
        //    ["3"] = new ModelInfo
        //    {
        //        Id = "3",
        //        Title = "Луна",
        //        Notes = "Хаскі",
        //        CreatedAt = DateTimeOffset.UtcNow
        //    }
        //}; //сховище де ключ id

        private readonly MySqlDbConnectionProvider _dbConnection;
        private ConcurrentDictionary<string, ModelInfo> _items = new();

        public MySqlModelProvider(MySqlDbConnectionProvider dbConnection)
        {
            _dbConnection = dbConnection;
        }

        #region SqlQueries

        const string sqlLoadAllModels = @"
        SELECT 
            id AS Id,
            title AS Title,
            notes AS Notes,
            create_date AS CreatedAt
        FROM models
ORDER BY id DESC;";

        const string sqlGetById = @"
        SELECT 
            id AS Id,
            title AS Title,
            notes AS Notes,
            create_date AS CreatedAt
        FROM models
        WHERE id = @Id";

        const string sqlGetListModel = @"
        SELECT 
            id AS Id,
            title AS Title,
            notes AS Notes,
            create_date AS CreatedAt
        FROM models
        ORDER BY id DESC
        LIMIT @Take OFFSET @Skip";

        const string sqlUpdate = @"UPDATE models
                      SET title = @Title,
                          notes = @Notes
                      WHERE id = @Id;";

        const string sqlCreateModel = @"
        INSERT INTO models (title, notes, create_date)
        VALUES (@Title, @Notes, @CreatedAt);

        SELECT 
            id AS Id,
            title AS Title,
            notes AS Notes,
            create_date AS CreatedAt
        FROM models
        WHERE id = LAST_INSERT_ID();";

        const string sqlSelect = @"SELECT id AS Id,
                             title AS Title,
                             notes AS Notes,
                             create_date AS CreatedAt
                      FROM models
                      WHERE id = @Id;";

        const string sqlDelete = "DELETE FROM models WHERE id = @Id";

        #endregion


        private async Task LoadAllModels()
        {
            await _dbConnection.OpenAsync();

            await using var connection = _dbConnection.GetRawConnection();

            var items = await _dbConnection.GetRawConnection().QueryAsync<ModelInfo>(sqlLoadAllModels);

            var _items = new ConcurrentDictionary<string, ModelInfo>(
                items.ToDictionary(m => m.Id)
            );
        }


        public int Count => _items.Count;

        public async Task<ModelInfo?> GetAsync(string id, CancellationToken ct = default)
        {
            //_items.TryGetValue(id, out var item);
            //return item;
            await using var connection = _dbConnection.GetRawConnection();

            return await connection.QueryFirstOrDefaultAsync<ModelInfo>(
                sqlGetById,
                new { Id = int.Parse(id) }
            );
        }

        public async IAsyncEnumerable<ModelInfo> ListAsync(int skip, int take, CancellationToken ct = default)
        {
            //var result = _items.Values.Skip(skip).Take(take);

            await using var connection = _dbConnection.GetRawConnection();

            var items = await connection.QueryAsync<ModelInfo>(
                sqlGetListModel,
                new { Skip = skip, Take = take }
            );

            foreach (var item in items)
            {
                yield return item;
            }
        }

        public async Task<ModelInfo> CreateAsync(ModelInfo item, CancellationToken ct = default)
        {
            item.CreatedAt = DateTime.UtcNow;

            await using var connection = _dbConnection.GetRawConnection();

            var created = await connection.QuerySingleAsync<ModelInfo>(sqlCreateModel, new
            {
                item.Title,
                item.Notes,
                item.CreatedAt
            });

            return created;
        }

        #region UpdateModels
        public async Task<ModelInfo?> UpdateAsync(string id, ModelRequest req, CancellationToken ct = default)
        {
            

            var rows = await _dbConnection.GetRawConnection()
                .ExecuteAsync(sqlUpdate, new
                {
                    Id = int.Parse(id),
                    Title = req.Title,
                    Notes = req.Notes
                });

            if (rows == 0)
                return null;
                        
            return await _dbConnection.GetRawConnection()
                .QueryFirstOrDefaultAsync<ModelInfo>(sqlSelect, new
                {
                    Id = int.Parse(id)
                });
        }
        #endregion


        public async Task<bool> DeleteAsync(string id, CancellationToken ct = default)
        {
            await _dbConnection.OpenAsync();

            var rows = await _dbConnection.GetRawConnection()
                .ExecuteAsync(sqlDelete, new { Id = int.Parse(id) });

            if (rows > 0)
            {
                _items.TryRemove(id, out _);
                return true;
            }

            return false;
        }


        async Task IHostedService.StartAsync(CancellationToken cancellationToken)
        {
            await LoadAllModels();
        }

        Task IHostedService.StopAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }
}
