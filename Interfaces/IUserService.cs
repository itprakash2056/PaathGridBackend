using PaathGridSelfBackend.DTOs;

namespace PaathGridSelfBackend.Interfaces
{
    public interface IUserService
    {
        Task<ApiResponse<UserResponseDto>> CreateAsync(CreateUserDto dto, string createdBy);
        Task<ApiResponse<UserResponseDto>> UpdateAsync(int id, UpdateUserDto dto, string updatedBy);
        Task<ApiResponse<UserResponseDto>> GetByIdAsync(int id);
        Task<ApiResponse<PagedResult<UserResponseDto>>> GetAllAsync(int page, int pageSize, int? schoolId);
        Task<ApiResponse<string>> ToggleActiveAsync(int id, string updatedBy);
    }
}
