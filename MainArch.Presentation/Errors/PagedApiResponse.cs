using MainArch.Application.Common;

namespace MainArch.Presentation.Errors
{
    public class PagedApiResponse<T> : ApiResponse
    {
        public IReadOnlyList<T> Result { get; set; } = Array.Empty<T>();

        public int PageSize { get; set; }
        public int PageIndex { get; set; }
        public int TotalCount { get; set; }
        public int Count { get; set; }
        public int TotalPages { get; set; }
        public bool MoveNext { get; set; }
        public bool MovePrevious { get; set; }

        public PagedApiResponse(int statusCode, string message, Pagination<T> page)
            : base(statusCode, message)
        {
            Result = page.Data;
            PageSize = page.PageSize;
            PageIndex = page.PageIndex;
            TotalCount = page.TotalCount;
            Count = page.Count;
            TotalPages = page.TotalPages;
            MoveNext = page.MoveNext;
            MovePrevious = page.MovePrevious;
        }
    }

}
