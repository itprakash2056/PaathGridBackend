using PaathGridSelfBackend.DTOs;

namespace PaathGridSelfBackend.Interfaces
{
    public interface IBillingService
    {
        Task<ApiResponse<BillingResponseDto>> CreateAsync(CreateBillingDto dto, string createdBy);
        Task<ApiResponse<List<BillingResponseDto>>> GetBySchoolAsync(int schoolId);
        Task<ApiResponse<string>> MarkAsPaidAsync(int billingId, string updatedBy);
    }
}
