namespace SchoolManagementSystem2.Models
{
    public abstract class PagedResultBase
    {
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int TotalRecords { get; set; }
        public int PageSize { get; set; }
        public string SearchString { get; set; }
        public string ControllerName { get; set; }
        public string ActionName { get; set; }
    }
}
