namespace WebAPI.Models
{
    public class PagedResult<T>
    {
        public int Total { get; set; }
        public IEnumerable<T> Data { get; set; }
    }
}
