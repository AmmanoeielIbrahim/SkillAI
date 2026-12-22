using SkillAI.Core.Abstractions.Specifications;
using SkillAI.Services.Specifications;
using SkillAI.Shared.Dtos.Careers;
using System;
using System.Collections.Generic;
using System.Text;

namespace SkillAI.Services.Implementation
{
    public class CareerService(IUnitOfWork _unitOfWork) : ICareerService
    {
        public async Task<ApiResponse<PagenatedResult<CareerResponse>>> GetAllCareersAsync(
            string? search = null,
            Guid? trackId = null,
            int? pageNumber = 1,
            int? pageSize = 10)
        {
            var careerRepo = _unitOfWork.GetGenericRepo<Career>();

            var countSpec = new CareerSpecification(search, trackId);
            var totalCount = await careerRepo.GetCountAsync(countSpec);

            var dataSpec = new CareerSpecification(search, trackId, pageNumber, pageSize);
            var careers = await careerRepo.GetAllAsync(dataSpec, withTracking: false);

            var data = careers.Select(c => new CareerResponse
            {
                Id = c.Id,
                Name = c.Name,
                TrackId = c.TrackId,
                TrackTitle = c.Track?.Title ?? string.Empty,
                SkillsCount = c.Skills?.Count ?? 0
            });

            var actualPageIndex = (dataSpec.Skip / dataSpec.Take) + 1;
            var actualPageSize = dataSpec.Take;

            return PagenatedResult<CareerResponse>.Success(
                actualPageIndex,
                actualPageSize,
                totalCount,
                data);
        }

        public async Task<ApiResponse<CareerResponse>> GetCareerByIdAsync(Guid id)
        {
            var career = await _unitOfWork.GetGenericRepo<Career>()
                .GetByIdAsync(new CareerSpecification(id));

            if (career is null)
                throw new NotFoundException($"Career was not found.");

            var dto = new CareerResponse
            {
                Id = career.Id,
                Name = career.Name,
                TrackId = career.TrackId,
                TrackTitle = career.Track?.Title ?? string.Empty,
                SkillsCount = career.Skills?.Count ?? 0
            };

            return ApiResponse<CareerResponse>.Success(dto);
        }

        public async Task<ApiResponse<CareerResponse>> CreateCareerAsync(CareerRequest request)
        {
            var name = request.Name.Trim();

            var track = await _unitOfWork.GetGenericRepo<Track>()
                .GetByIdAsync(new TrackSpecification(request.TrackId));
            if (track is null)
                throw new NotFoundException($"Track was not found.");

            var careerRepo = _unitOfWork.GetGenericRepo<Career>();

            var existingCount = await careerRepo.GetCountAsync(
                new CareerByNameAndTrackSpecification(name, request.TrackId));
            if (existingCount > 0)
                throw new ConflictException($"Career '{name}' already exists in this track.");

            var career = new Career
            {
                Name = name,
                TrackId = request.TrackId
            };

            await careerRepo.AddAsync(career);
            await _unitOfWork.SaveChangesAsync();

            var dto = new CareerResponse
            {
                Id = career.Id,
                Name = career.Name,
                TrackId = career.TrackId,
                TrackTitle = track.Title,
                SkillsCount = 0
            };

            return ApiResponse<CareerResponse>.Success(dto);
        }

        public async Task<ApiResponse<CareerResponse>> UpdateCareerAsync(Guid id, CareerRequest request)
        {
            var name = request.Name.Trim();
            var careerRepo = _unitOfWork.GetGenericRepo<Career>();

            var career = await careerRepo.GetByIdAsync(new CareerSpecification(id));
            if (career is null)
                throw new NotFoundException($"Career was not found.");

            var trackTitle = career.Track?.Title ?? string.Empty;
            Track? newTrack = null;

            var trackChanged = career.TrackId != request.TrackId;
            var nameChanged = career.Name.ToLower() != name.ToLower();

            if (trackChanged)
            {
                newTrack = await _unitOfWork.GetGenericRepo<Track>()
                    .GetByIdAsync(new TrackSpecification(request.TrackId));
                if (newTrack is null)
                    throw new NotFoundException($"Track was not found.");

                trackTitle = newTrack.Title;
            }

            if (nameChanged || trackChanged)
            {
                var existingCount = await careerRepo.GetCountAsync(
                    new CareerByNameAndTrackSpecification(name, request.TrackId));
                if (existingCount > 0)
                    throw new ConflictException($"Career '{name}' already exists in this track.");
            }

            career.Name = name;
            career.TrackId = request.TrackId;
            if (newTrack is not null)
                career.Track = newTrack;

            await _unitOfWork.SaveChangesAsync();

            var dto = new CareerResponse
            {
                Id = career.Id,
                Name = career.Name,
                TrackId = career.TrackId,
                TrackTitle = trackTitle,
                SkillsCount = career.Skills?.Count ?? 0
            };

            return ApiResponse<CareerResponse>.Success(dto);
        }

        public async Task<ApiResponse<bool>> DeleteCareerAsync(Guid id)
        {
            var careerRepo = _unitOfWork.GetGenericRepo<Career>();

            var career = await careerRepo.GetByIdAsync(new CareerSpecification(id));
            if (career is null)
                throw new NotFoundException($"Career was not found.");

            if (career.Skills != null && career.Skills.Count > 0)
                throw new ConflictException(
                    $"Cannot delete career '{career.Name}' because it has {career.Skills.Count} linked skill(s).");

            careerRepo.Delete(career);
            await _unitOfWork.SaveChangesAsync();

            return ApiResponse<bool>.Success(true);
        }
    }
}
