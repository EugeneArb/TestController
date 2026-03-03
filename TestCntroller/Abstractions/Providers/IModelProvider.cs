using TestCntroller.Models;

namespace TestCntroller.Abstractions.Providers
{
    public interface IModelProvider : IHostedService
    {
        Task<ModelInfo?> GetAsync(string id, CancellationToken ct = default);
        IAsyncEnumerable<ModelInfo> ListAsync(int skip, int take, CancellationToken ct = default);
        Task<ModelInfo> CreateAsync(ModelInfo item, CancellationToken ct = default);
        Task<ModelInfo?> UpdateAsync(string id, Action<ModelInfo> update, CancellationToken ct = default);
        Task<bool> DeleteAsync(string id, CancellationToken ct = default);
        int Count { get; }
    }
}
