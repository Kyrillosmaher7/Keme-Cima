using AutoMapper;
using EyeScenceApp.Application.Bases;
using EyeScenceApp.Application.DTOs.DigitalContent;
using EyeScenceApp.Application.DTOs.Images;
using EyeScenceApp.Application.IServices;
using EyeScenceApp.Domain.Entities;
using EyeScenceApp.Domain.Enums;
using EyeScenceApp.Domain.Wrappers;

using EyeScenceApp.Application.Common.Caching;

namespace EyeScenceApp.Infrastructure.Services
{
    public partial class DigitalContentService : IDigitalContentService
    {
        public async Task<Response<PaginatedResult<DigitalContentDTO>>> GetDigitalContentsInGenre(int GenreId, int pageNumber = 1, int pageSize = 20)
        {
            if (pageNumber <= 0 || pageSize <= 0)
            {
                return _responseHandler.BadRequest<PaginatedResult<DigitalContentDTO>>("Pagination Request is Invalid");
            }

            var cacheKey = CacheKeys.DigitalContent.ByGenre(
                GenreId,
                pageNumber,
                pageSize);

            var paginatedResult =
                await _cacheService.GetOrCreateAsync(cacheKey,

                    async cancellationToken =>
                    {
                        // 1. Retrieve content belonging to the genre.
                        var digitalContent =
                            _digitalContentRepository
                                .GetDigitalContentsByGenre(GenreId);

                        // 2. Project entities into DTOs.
                        var projectedQuery =
                            _mapper.ProjectTo<DigitalContentDTO>(
                                digitalContent);

                        // 3. Paginate results.
                        var result =
                            await projectedQuery.ToPaginatedListAsync(
                                pageNumber,
                                pageSize);

                        // 4. Retrieve images for the current page.
                        if (result.Data is not null && result.Data.Any())
                        {
                            var contentIds = result.Data
                                .Select(data => data.Id)
                                .ToList();

                            var resultsImages =
                                await _imagesRepository
                                    .GetImagesByOwnersIds(
                                        contentIds,
                                        ImageOwnerType.DigitalContent);

                            // 5. Attach images to DTOs.
                            foreach (var content in result.Data)
                            {
                                var images =
                                    resultsImages.GetValueOrDefault(
                                        content.Id)
                                    ?? Enumerable.Empty<Image>();

                                content.Images =
                                    _mapper.Map<IEnumerable<ImageDTO>>(
                                        images);
                            }
                        }

                        return result;
                    },

                    expiration: CachePolicies.Medium,

                    tags:
                    [
                        "digital-content",
                        $"digital-content:genre:{GenreId}"
                    ],

                    cancellationToken: CancellationToken.None
                );

            if (paginatedResult.Data is null || !paginatedResult.Data.Any())
            {
                return _responseHandler.NotFound<PaginatedResult<DigitalContentDTO>>("No Digital Content Found!");
            }

            return _responseHandler.Success(
                paginatedResult,
                "retrived Succesfully!");
        }
    }
}

