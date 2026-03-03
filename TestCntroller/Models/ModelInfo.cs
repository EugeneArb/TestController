namespace TestCntroller.Models
{
    public sealed class ModelInfo
    {
        public string Id { get; set; } = default!;
        public string Title { get; set; } = default!;
        public string? Notes { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        //public DateTimeOffset? CompletedAt { get; set; }
    }

    public class CreateModelRequest
    {
        public string Title { get; set; } = default!;
        public string? Notes { get; set; }
    }

}
