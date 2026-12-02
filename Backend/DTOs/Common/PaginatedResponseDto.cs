namespace StockFlow.DTOs.Common
{
    /// <summary>
    /// Paginated API response wrapper. Extends ApiResponseDto with pagination metadata.
    /// </summary>
    public class PaginatedResponseDto<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }

        public static PaginatedResponseDto<T> Create(T data, int totalCount, int pageNumber, int pageSize, string message = "Success")
        {
            return new PaginatedResponseDto<T>
            {
                Success = true,
                Message = message,
                Data = data,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
            };
        }
    }
}
