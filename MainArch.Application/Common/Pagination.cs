using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainArch.Application.Common
{
    public class Pagination<T>
    {
        public Pagination(int pageSize, int pageIndex, int count, IReadOnlyList<T> data)
        {
            PageSize = pageSize;
            PageIndex = pageIndex;
            TotalCount = count;
            Data = data;
        }

        public int PageSize { get; set; } 
        public int PageIndex { get; set; } 
        public int TotalCount { get; set; } 
        public int Count => Data?.Count ?? 0;

        public int TotalPages => PageSize <= 0
        ? 0
        : (int)Math.Ceiling(TotalCount / (double)PageSize);

        public bool MoveNext => PageIndex < TotalPages;

        public bool MovePrevious => PageIndex > 1;
        public IReadOnlyList<T> Data { get; set; } 


    }
}
