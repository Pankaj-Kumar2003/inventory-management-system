namespace StockFlow.DTOs.Common
{
    /// <summary>
    /// Generic API response wrapper for consistent response format.
    /// </summary>
    public class ApiResponseDto<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }

        public static ApiResponseDto<T> SuccessResponse(T data, string message = "Success")
        {
            return new ApiResponseDto<T> { Success = true, Message = message, Data = data };
        }

        public static ApiResponseDto<T> FailResponse(string message)
        {
            return new ApiResponseDto<T> { Success = false, Message = message, Data = default };
        }
    }
}
