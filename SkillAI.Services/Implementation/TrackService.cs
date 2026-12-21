using SkillAI.Core.Abstractions.Specifications;
using SkillAI.Services.Specifications;
using SkillAI.Shared.Dtos.Tracks;
using System;
using System.Collections.Generic;
using System.Text;

namespace SkillAI.Services.Implementation
{
    public class TrackService(IUnitOfWork _unitOfWork) : ITrackService
    {
        public async Task<ApiResponse<TrackResponse>> CreateTrackAsync(CreateTrackRequest request)
        {
            var title = request.Title.Trim();
            var description = string.IsNullOrWhiteSpace(request.Description)
                ? null
                : request.Description.Trim();

            var trackRepo = _unitOfWork.GetGenericRepo<Track>();

            var existingCount = await trackRepo.GetCountAsync(new TrackByTitleSpecification(title));
            if (existingCount > 0)
                throw new ConflictException($"Track '{title}' already exists.");

            var track = new Track
            {
                Title = title,
                Description = description
            };

            await trackRepo.AddAsync(track);
            await _unitOfWork.SaveChangesAsync();

            var dto = new TrackResponse
            {
                Id = track.Id,
                Title = track.Title,
                Description = track.Description,
                CareersCount = 0
            };

            return ApiResponse<TrackResponse>.Success(dto);
        }

        public async Task<ApiResponse<bool>> DeleteTrackAsync(Guid id)
        {
            var trackRepo = _unitOfWork.GetGenericRepo<Track>();

            var track = await trackRepo.GetByIdAsync(new TrackSpecification(id));
            if (track is null)
                throw new NotFoundException($"Track with id '{id}' was not found.");

            if (track.Careers != null && track.Careers.Count > 0)
                throw new ConflictException($"Cannot delete track '{track.Title}' because it has {track.Careers.Count} linked career(s).");

            trackRepo.Delete(track);
            await _unitOfWork.SaveChangesAsync();

            return ApiResponse<bool>.Success(true);
        }

        public async Task<ApiResponse<PagenatedResult<TrackResponse>>> GetAllTracksAsync(string? search = null, int? pageNumber = 1, int? pageSize = 10)
        {
            var trackRepo = _unitOfWork.GetGenericRepo<Track>();

            var countSpec = new TrackSpecification(search);
            var totalCount = await trackRepo.GetCountAsync(countSpec);

            var dataSpec = new TrackSpecification(search, pageNumber, pageSize);
            var tracks = await trackRepo.GetAllAsync(dataSpec, withTracking: false);

            var data = tracks.Select(t => new TrackResponse
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                CareersCount = t.Careers.Count
            });

            var actualPageIndex = (dataSpec.Skip / dataSpec.Take) + 1;
            var actualPageSize = dataSpec.Take;

            return PagenatedResult<TrackResponse>.Success(
                actualPageIndex,
                actualPageSize,
                totalCount,
                data);
        }

        public async Task<ApiResponse<TrackResponse>> GetTrackByIdAsync(Guid id)
        {
            var spec = new TrackSpecification(id);
            var track = await _unitOfWork.GetGenericRepo<Track>().GetByIdAsync(spec)
                ?? throw new NotFoundException("Track not found.");
            var dto = new TrackResponse
            {
                Id = track.Id,
                Title = track.Title,
                Description = track.Description,
                CareersCount = track.Careers.Count
            };
            return ApiResponse<TrackResponse>.Success(dto);
        }

        public async Task<ApiResponse<TrackResponse>> UpdateTrackAsync(Guid id, UpdateTrackRequest request)
        {
            var title = request.Title.Trim();
            var description = string.IsNullOrWhiteSpace(request.Description)
                ? null
                : request.Description.Trim();

            var trackRepo = _unitOfWork.GetGenericRepo<Track>();
            var track = await trackRepo.GetByIdAsync(new TrackSpecification(id));
            if (track is null)
                throw new NotFoundException($"Track with id '{id}' was not found.");

            if (track.Title.ToLower() != title.ToLower())
            {
                var existingCount = await trackRepo.GetCountAsync(new TrackByTitleSpecification(title));
                if (existingCount > 0)
                    throw new ConflictException($"Track '{title}' already exists.");
            }

            track.Title = title;
            track.Description = description;

            await _unitOfWork.SaveChangesAsync();

            var dto = new TrackResponse
            {
                Id = track.Id,
                Title = track.Title,
                Description = track.Description,
                CareersCount = track.Careers?.Count ?? 0
            };

            return ApiResponse<TrackResponse>.Success(dto);
        }

    }
}
