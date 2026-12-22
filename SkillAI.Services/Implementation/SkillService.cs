using SkillAI.Services.Specifications;
using SkillAI.Shared.Dtos.Skills;
using SkillAI.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SkillAI.Services.Implementation
{
    public class SkillService(IUnitOfWork _unitOfWork) : ISkillService
    {
        public async Task<ApiResponse<PagenatedResult<SkillResponse>>> GetAllSkillsAsync(
            string? search = null,
            Difficulty? difficulty = null,
            int? pageNumber = 1,
            int? pageSize = 10)
        {
            var skillRepo = _unitOfWork.GetGenericRepo<Skill>();

            var countSpec = new SkillSpecification(search, difficulty);
            var totalCount = await skillRepo.GetCountAsync(countSpec);

            var dataSpec = new SkillSpecification(search, difficulty, pageNumber, pageSize);
            var skills = await skillRepo.GetAllAsync(dataSpec, withTracking: false);

            var data = skills.Select(s => new SkillResponse
            {
                Id = s.Id,
                Name = s.Name,
                Description = s.Description,
                GainPoints = s.GainPoints,
                Difficulty = s.Difficulty,
                DependenciesCount = s.Dependencies?.Count ?? 0,
                ResourcesCount = s.Resources?.Count ?? 0
            });

            var actualPageIndex = (dataSpec.Skip / dataSpec.Take) + 1;
            var actualPageSize = dataSpec.Take;

            return PagenatedResult<SkillResponse>.Success(
                actualPageIndex,
                actualPageSize,
                totalCount,
                data);
        }

        public async Task<ApiResponse<SkillResponse>> GetSkillByIdAsync(Guid id)
        {
            var skill = await _unitOfWork.GetGenericRepo<Skill>()
                .GetByIdAsync(new SkillSpecification(id));

            if (skill is null)
                throw new NotFoundException($"Skill was not found.");

            var dto = new SkillResponse
            {
                Id = skill.Id,
                Name = skill.Name,
                Description = skill.Description,
                GainPoints = skill.GainPoints,
                Difficulty = skill.Difficulty,
                DependenciesCount = skill.Dependencies?.Count ?? 0,
                ResourcesCount = skill.Resources?.Count ?? 0
            };

            return ApiResponse<SkillResponse>.Success(dto);
        }

        public async Task<ApiResponse<SkillResponse>> CreateSkillAsync(SkillRequest request)
        {
            var name = request.Name.Trim();
            var skillRepo = _unitOfWork.GetGenericRepo<Skill>();

            var existingCount = await skillRepo.GetCountAsync(new SkillByNameSpecification(name));
            if (existingCount > 0)
                throw new ConflictException($"Skill '{name}' already exists.");

            var skill = new Skill
            {
                Name = name,
                Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
                GainPoints = request.GainPoints,
                Difficulty = request.Difficulty
            };

            await skillRepo.AddAsync(skill);
            await _unitOfWork.SaveChangesAsync();

            var dto = new SkillResponse
            {
                Id = skill.Id,
                Name = skill.Name,
                Description = skill.Description,
                GainPoints = skill.GainPoints,
                Difficulty = skill.Difficulty,
                DependenciesCount = 0,
                ResourcesCount = 0
            };

            return ApiResponse<SkillResponse>.Success(dto);
        }

        public async Task<ApiResponse<SkillResponse>> UpdateSkillAsync(Guid id, SkillRequest request)
        {
            var name = request.Name.Trim();
            var skillRepo = _unitOfWork.GetGenericRepo<Skill>();

            var skill = await skillRepo.GetByIdAsync(new SkillSpecification(id));
            if (skill is null)
                throw new NotFoundException($"Skill was not found.");

            if (skill.Name.ToLower() != name.ToLower())
            {
                var existingCount = await skillRepo.GetCountAsync(new SkillByNameSpecification(name));
                if (existingCount > 0)
                    throw new ConflictException($"Skill '{name}' already exists.");
            }

            skill.Name = name;
            skill.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
            skill.GainPoints = request.GainPoints;
            skill.Difficulty = request.Difficulty;

            await _unitOfWork.SaveChangesAsync();

            var dto = new SkillResponse
            {
                Id = skill.Id,
                Name = skill.Name,
                Description = skill.Description,
                GainPoints = skill.GainPoints,
                Difficulty = skill.Difficulty,
                DependenciesCount = skill.Dependencies?.Count ?? 0,
                ResourcesCount = skill.Resources?.Count ?? 0
            };

            return ApiResponse<SkillResponse>.Success(dto);
        }

        public async Task<ApiResponse<bool>> DeleteSkillAsync(Guid id)
        {
            var skillRepo = _unitOfWork.GetGenericRepo<Skill>();

            var skill = await skillRepo.GetByIdAsync(new SkillSpecification(id));
            if (skill is null)
                throw new NotFoundException($"Skill was not found.");

            if (skill.Resources != null && skill.Resources.Count > 0)
                throw new ConflictException(
                    $"Cannot delete skill '{skill.Name}' because it has {skill.Resources.Count} linked resource(s).");

            if (skill.Dependencies != null && skill.Dependencies.Count > 0)
                throw new ConflictException(
                    $"Cannot delete skill '{skill.Name}' because it has {skill.Dependencies.Count} linked dependency(ies).");

            skillRepo.Delete(skill);
            await _unitOfWork.SaveChangesAsync();

            return ApiResponse<bool>.Success(true);
        }
    }
}
