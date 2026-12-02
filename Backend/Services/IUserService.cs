using StockFlow.DTOs.Common;
using StockFlow.DTOs.User;

namespace StockFlow.Services
{
    public interface IUserService
    {
        Task<ApiResponseDto<UserResponseDto>> CreateUserAsync(CreateUserDto createUserDto);
    }
}
