using SkillAI.Services.Specifications;
using SkillAI.Shared.Dtos.Resources;
using SkillAI.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SkillAI.Services.Implementation
{
    public class ResourceService(IUnitOfWork _unitOfWork) : IResourceService
    {
        public async Task<ApiResponse<PagenatedResult<ResourceResponse>>> GetAllResourcesAsync(
            Guid skillId,
            string? search = null,
            Difficulty? difficulty = null,
            ResourceType? type = null,
            int? pageNumber = 1,
            int? pageSize = 10)
        {
            var resourceRepo = _unitOfWork.GetGenericRepo<Resource>();

            var countSpec = new ResourceSpecification(skillId, search, difficulty, type);
            var totalCount = await resourceRepo.GetCountAsync(countSpec);

            var dataSpec = new ResourceSpecification(skillId, search, difficulty, type, pageNumber, pageSize);
            var resources = await resourceRepo.GetAllAsync(dataSpec, withTracking: false);

            var data = resources.Select(r => new ResourceResponse
            {
                Id = r.Id,
                Title = r.Title,
                Url = r.Url,
                Difficulty = r.Difficulty,
                Type = r.Type,
                DurationMinutes = r.DurationMinutes,
                Provider = r.Provider,
                SkillId = r.SkillId,
                SkillName = r.Skill?.Name ?? string.Empty
            });

            var actualPageIndex = (dataSpec.Skip / dataSpec.Take) + 1;
            var actualPageSize = dataSpec.Take;

            return PagenatedResult<ResourceResponse>.Success(
                actualPageIndex,
                actualPageSize,
                totalCount,
                data);
        }

        public async Task<ApiResponse<ResourceResponse>> GetResourceByIdAsync(Guid id)
        {
            var resource = await _unitOfWork.GetGenericRepo<Resource>()
                .GetByIdAsync(new ResourceSpecification(id));

            if (resource is null)
                throw new NotFoundException($"Resource with id '{id}' was not found.");

            var dto = new ResourceResponse
            {
                Id = resource.Id,
                Title = resource.Title,
                Url = resource.Url,
                Difficulty = resource.Difficulty,
                Type = resource.Type,
                DurationMinutes = resource.DurationMinutes,
                Provider = resource.Provider,
                SkillId = resource.SkillId,
                SkillName = resource.Skill?.Name ?? string.Empty
            };

            return ApiResponse<ResourceResponse>.Success(dto);
        }

        public async Task<ApiResponse<ResourceResponse>> CreateResourceAsync(ResourceRequest request)
        {
            var title = request.Title.Trim();
            var url = request.Url.Trim();
            var provider = request.Provider.Trim();

            var skill = await _unitOfWork.GetGenericRepo<Skill>()
                .GetByIdAsync(new SkillSpecification(request.SkillId));
            if (skill is null)
                throw new NotFoundException($"Skill with id was not found.");

            var resourceRepo = _unitOfWork.GetGenericRepo<Resource>();

            var existingCount = await resourceRepo.GetCountAsync(
                new ResourceByUrlAndSkillSpecification(url, request.SkillId));
            if (existingCount > 0)
                throw new ConflictException($"Resource with URL '{url}' already exists for this skill.");

            var resource = new Resource
            {
                Title = title,
                Url = url,
                Difficulty = request.Difficulty,
                Type = request.Type,
                DurationMinutes = request.DurationMinutes,
                Provider = provider,
                SkillId = request.SkillId
            };

            await resourceRepo.AddAsync(resource);
            await _unitOfWork.SaveChangesAsync();

            var dto = new ResourceResponse
            {
                Id = resource.Id,
                Title = resource.Title,
                Url = resource.Url,
                Difficulty = resource.Difficulty,
                Type = resource.Type,
                DurationMinutes = resource.DurationMinutes,
                Provider = resource.Provider,
                SkillId = resource.SkillId,
                SkillName = skill.Name
            };

            return ApiResponse<ResourceResponse>.Success(dto);
        }

        public async Task<ApiResponse<ResourceResponse>> UpdateResourceAsync(Guid id, ResourceRequest request)
        {
            var title = request.Title.Trim();
            var url = request.Url.Trim();
            var provider = request.Provider.Trim();

            var resourceRepo = _unitOfWork.GetGenericRepo<Resource>();

            var resource = await resourceRepo.GetByIdAsync(new ResourceSpecification(id));
            if (resource is null)
                throw new NotFoundException($"Resource was not found.");

            var skillName = resource.Skill?.Name ?? string.Empty;
            Skill? newSkill = null;

            var skillChanged = resource.SkillId != request.SkillId;
            var urlChanged = resource.Url.ToLower() != url.ToLower();

            if (skillChanged)
            {
                newSkill = await _unitOfWork.GetGenericRepo<Skill>()
                    .GetByIdAsync(new SkillSpecification(request.SkillId));
                if (newSkill is null)
                    throw new NotFoundException($"Skill was not found.");

                skillName = newSkill.Name;
            }

            if (urlChanged || skillChanged)
            {
                var existingCount = await resourceRepo.GetCountAsync(
                    new ResourceByUrlAndSkillSpecification(url, request.SkillId));
                if (existingCount > 0)
                    throw new ConflictException($"Resource with URL '{url}' already exists for this skill.");
            }

            resource.Title = title;
            resource.Url = url;
            resource.Difficulty = request.Difficulty;
            resource.Type = request.Type;
            resource.DurationMinutes = request.DurationMinutes;
            resource.Provider = provider;
            resource.SkillId = request.SkillId;
            if (newSkill is not null)
                resource.Skill = newSkill;

            await _unitOfWork.SaveChangesAsync();

            var dto = new ResourceResponse
            {
                Id = resource.Id,
                Title = resource.Title,
                Url = resource.Url,
                Difficulty = resource.Difficulty,
                Type = resource.Type,
                DurationMinutes = resource.DurationMinutes,
                Provider = resource.Provider,
                SkillId = resource.SkillId,
                SkillName = skillName
            };

            return ApiResponse<ResourceResponse>.Success(dto);
        }

        public async Task<ApiResponse<bool>> DeleteResourceAsync(Guid id)
        {
            var resourceRepo = _unitOfWork.GetGenericRepo<Resource>();

            var resource = await resourceRepo.GetByIdAsync(new ResourceSpecification(id));
            if (resource is null)
                throw new NotFoundException($"Resource was not found.");

            resourceRepo.Delete(resource);
            await _unitOfWork.SaveChangesAsync();

            return ApiResponse<bool>.Success(true);
        }
    }
}
