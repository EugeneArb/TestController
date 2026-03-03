using Dapper;
using System.Collections.Concurrent;
using TestCntroller.Abstractions.Providers;
using TestCntroller.Models;

namespace TestCntroller.Providers
{
    public class ModelProvider : IModelProvider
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

        public ModelProvider(MySqlDbConnectionProvider dbConnection)
        {
            _dbConnection = dbConnection;
        }

        private async Task LoadAllModels()
        {
            await _dbConnection.OpenAsync();

            const string sql = @"
        SELECT 
            id AS Id,
            title AS Title,
            notes AS Notes,
            create_date AS CreatedAt
        FROM models";

            await using var connection = _dbConnection.GetRawConnection();

            var items = await _dbConnection.GetRawConnection().QueryAsync<ModelInfo>(sql);

            var _items = new ConcurrentDictionary<string, ModelInfo>(
                items.ToDictionary(m => m.Id)
            );
        }


        public int Count => _items.Count;

        public async Task<ModelInfo?> GetAsync(string id, CancellationToken ct = default)
        {
            //_items.TryGetValue(id, out var item);
            //return item;
            const string sql = @"
        SELECT 
            id AS Id,
            title AS Title,
            notes AS Notes,
            create_date AS CreatedAt
        FROM models
        WHERE id = @Id";

            await using var connection = _dbConnection.GetRawConnection();

            return await connection.QueryFirstOrDefaultAsync<ModelInfo>(
                sql,
                new { Id = int.Parse(id) }
            );
        }

        public async IAsyncEnumerable<ModelInfo> ListAsync(int skip, int take, CancellationToken ct = default)
        {
            //var result = _items.Values.Skip(skip).Take(take);

            const string sql = @"
        SELECT 
            id AS Id,
            title AS Title,
            notes AS Notes,
            create_date AS CreatedAt
        FROM models
        ORDER BY id
        LIMIT @Take OFFSET @Skip";

            await using var connection = _dbConnection.GetRawConnection();

            var items = await connection.QueryAsync<ModelInfo>(
                sql,
                new { Skip = skip, Take = take }
            );

            foreach (var item in items)
            {
                yield return item;
            }
        }

        public async Task<ModelInfo> CreateAsync(ModelInfo item, CancellationToken ct = default)
        {
            const string sql = @"
        INSERT INTO models (title, notes, create_date)
        VALUES (@Title, @Notes, @CreatedAt);

        SELECT 
            id AS Id,
            title AS Title,
            notes AS Notes,
            create_date AS CreatedAt
        FROM models
        WHERE id = LAST_INSERT_ID();";

            item.CreatedAt = DateTime.UtcNow;

            await using var connection = _dbConnection.GetRawConnection();

            var created = await connection.QuerySingleAsync<ModelInfo>(sql, new
            {
                item.Title,
                item.Notes,
                item.CreatedAt
            });

            return created;
        }


        public async Task<ModelInfo?> UpdateAsync(string id, Action<ModelInfo> update, CancellationToken ct = default)
        {
            //if (!_items.TryGetValue(id, out var item))
            //    return null;

            //update(item);

            //await _dbConnection.OpenAsync();

            var sqlSelect = @"SELECT id AS Id, title AS Title, notes AS Notes, create_date AS CreatedAt
                      FROM models
                      WHERE id = @Id;";

            var item = await _dbConnection.GetRawConnection()
                .QueryFirstOrDefaultAsync<ModelInfo>(sqlSelect, new { Id = int.Parse(id) });

            if (item == null)
                return null;

            //update(item);

            var sqlUpdate = @"UPDATE models
                      SET title = @Title,
                          notes = @Notes
                      WHERE id = @Id;";

            await _dbConnection.GetRawConnection()
                .ExecuteAsync(sqlUpdate, new
                {
                    Id = int.Parse(id),
                    Title = item.Title,
                    Notes = item.Notes
                });

            var updatedItem = await _dbConnection.GetRawConnection()
                .QueryFirstOrDefaultAsync<ModelInfo>(sqlSelect, new { Id = int.Parse(id) });

            return updatedItem;
        }


        public async Task<bool> DeleteAsync(string id, CancellationToken ct = default)
        {
            await _dbConnection.OpenAsync();

            var sql = "DELETE FROM models WHERE id = @Id";

            var rows = await _dbConnection.GetRawConnection()
                .ExecuteAsync(sql, new { Id = int.Parse(id) });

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
            throw new NotImplementedException();
        }
    }
}
