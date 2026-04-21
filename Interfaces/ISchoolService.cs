using PaathGridSelfBackend.DTOs;

namespace PaathGridSelfBackend.Interfaces
{
    public interface ISchoolService
    {
        Task<ApiResponse<SchoolResponseDto>> CreateAsync(CreateSchoolDto dto, string createdBy);
        Task<ApiResponse<SchoolResponseDto>> UpdateAsync(int id, UpdateSchoolDto dto, string updatedBy);
        Task<ApiResponse<SchoolResponseDto>> GetByIdAsync(int id);
        Task<ApiResponse<PagedResult<SchoolResponseDto>>> GetAllAsync(int page, int pageSize, string? search);
        Task<ApiResponse<string>> ToggleActiveAsync(int id, string updatedBy);
        Task<ApiResponse<string>> UploadLogoAsync(int id, IFormFile file, string updatedBy);
    }
}
