namespace TestCntroller.Models
{
    public class Show
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public required List<string> Genres { get; set; } = new List<string>();
        public string? Language { get; set; }
        public string? Status { get; set; }
        public Rating? Rating { get; set; }
    }

    public class Rating
    {
        public double? Average { get; set; }
    }
}