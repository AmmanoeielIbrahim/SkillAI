using SkillAI.Shared.Dtos.Careers;
using System;
using System.Collections.Generic;
using System.Text;

namespace SkillAI.ServicesAbstraction.Abstractions
{
    public interface ICareerService
    {
        Task<ApiResponse<PagenatedResult<CareerResponse>>> GetAllCareersAsync(
            string? search = null,
            Guid? trackId = null,
            int? pageNumber = 1,
            int? pageSize = 10);

        Task<ApiResponse<CareerResponse>> GetCareerByIdAsync(Guid id);
        Task<ApiResponse<CareerResponse>> CreateCareerAsync(CareerRequest request);
        Task<ApiResponse<CareerResponse>> UpdateCareerAsync(Guid id, CareerRequest request);
        Task<ApiResponse<bool>> DeleteCareerAsync(Guid id);
    }
}
