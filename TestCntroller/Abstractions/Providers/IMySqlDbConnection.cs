namespace TestCntroller.Abstractions.Providers
{
    public interface IMySqlDbConnection
    {
        Task OpenAsync(CancellationToken ct = default);
        Task CloseAsync(CancellationToken ct = default);
        bool IsOpen { get; }
    }
}
