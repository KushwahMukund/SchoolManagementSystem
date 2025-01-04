namespace SchoolManagementSystem2.Models
{
    public class PagedResult<T> : PagedResultBase where T : class
    {
        public T Model { get; set; }
        public List<T> Results { get; set; }
        public PagedResult()
        {
            Results = new List<T>();
        }

    }
}
