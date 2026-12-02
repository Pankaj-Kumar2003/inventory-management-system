using StockFlow.DTOs.Auth;
using StockFlow.DTOs.Common;

namespace StockFlow.Services
{
    public interface IAuthService
    {
        Task<ApiResponseDto<AuthResponseDto>> LoginAsync(LoginDto loginDto);
    }
}
