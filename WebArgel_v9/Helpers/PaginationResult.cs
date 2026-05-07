namespace WebArgel_v9.Helpers
{
    public class PaginationResult<T>
    {
        public List<T> Items { get; set; } = new();
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }

        public PaginationResult(IEnumerable<T> source, int page, int pageSize)
        {
            var data = source.ToList();
            CurrentPage = page;
            TotalPages = (int)Math.Ceiling(data.Count / (double)pageSize);
            Items = data.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        }
    }
}
