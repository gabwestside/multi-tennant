using System.Text.Json.Serialization;

namespace MarketMultiTenant.Application.DTOs.Common
{
    public class PagedResult<T>
    {
        public IEnumerable<T> Data { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);

        [JsonIgnore]
        public bool HasNextPage => PageNumber < TotalPages;
        [JsonIgnore]
        public bool HasPreviousPage => PageNumber > 1;

        public PagedResult(IEnumerable<T> data, int pageNumber, int pageSize, int totalCount)
        {
            Data = data;
            PageNumber = pageNumber;
            PageSize = pageSize;
            TotalCount = totalCount;
        }
    }
}