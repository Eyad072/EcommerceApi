namespace Ecommerce.Core.Helpers
{
    public class PaginatedResponse<T>
    {
        public List<T> Items { get; set; } = new();
        public int TotalCount { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }

        public bool HasNext {  get; set; }
        public bool HasPrevious { get; set; }
        

    }
    public static class PaginationHelper
    {
        public static PaginatedResponse<T> Paginate<T>(IQueryable<T> query, int Page, int PageSize)
        {
            int TotalCount = query.Count();
            int TotalPages = (int)Math.Ceiling(TotalCount / (double)PageSize);

            var items = query.Skip((Page - 1) * PageSize).Take(PageSize).ToList();

            return new PaginatedResponse<T>
            {
                Items = items,
                TotalCount = TotalCount,
                CurrentPage = Page,
                TotalPages = TotalPages,
                HasNext = Page < TotalPages,
                HasPrevious = Page > 1
            };



        }
    }
}
