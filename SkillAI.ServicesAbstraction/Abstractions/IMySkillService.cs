using SkillAI.Shared.Dtos.Skills;
using System;
using System.Collections.Generic;
using System.Text;

namespace SkillAI.ServicesAbstraction.Abstractions
{
    public interface IMySkillService
    {
        Task<ApiResponse<List<MySkillItemResponse>>> GetCompletedSkillsAsync(Guid userId);
        Task<ApiResponse<List<MySkillItemResponse>>> GetInProgressSkillsAsync(Guid userId);
        Task<ApiResponse<MySkillsXpResponse>> AddSkillsAsync(Guid userId, AddMySkillsRequest request);
        Task<ApiResponse<MySkillsXpResponse>> UpdateSkillStatusAsync(Guid userId, Guid skillId, UpdateMySkillStatusRequest request);
        Task<ApiResponse<MySkillsXpResponse>> RemoveSkillAsync(Guid userId, Guid skillId);
    }
}
