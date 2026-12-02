namespace StockFlow.DTOs.Product
{
    /// <summary>
    /// Query parameters for searching and paginating products.
    /// </summary>
    public class ProductQueryDto
    {
        public string? Search { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
