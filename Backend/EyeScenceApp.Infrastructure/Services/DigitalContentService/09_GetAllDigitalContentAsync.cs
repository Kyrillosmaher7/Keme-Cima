
using AutoMapper;

using EyeScenceApp.Application.Common.Caching;
using EyeScenceApp.Application.Bases;
using EyeScenceApp.Application.DTOs.DigitalContent;
using EyeScenceApp.Application.DTOs.Images;
using EyeScenceApp.Application.IServices;
using EyeScenceApp.Domain.Entities;
using EyeScenceApp.Domain.Enums;
using EyeScenceApp.Domain.FiltrationTools;
using EyeScenceApp.Domain.RepositoriesInterfaces;
using EyeScenceApp.Domain.Wrappers;
using Microsoft.IdentityModel.Tokens;

namespace EyeScenceApp.Infrastructure.Services
{
    public partial class DigitalContentService : IDigitalContentService
    {
        public async Task<Response<PaginatedResult<DigitalContentDTO>>> GetAllDigitalContentAsync(int pageNumber = 1, int pageSize = 20)
        {
            if (pageNumber <= 0 || pageSize <= 0)
            {
                return _responseHandler.BadRequest<PaginatedResult<DigitalContentDTO>>("Pagination Request is Invalid");
            }

            var digitalContent = _digitalContentRepository.GetDigitalContents();

            if (digitalContent is null)
            {
                return _responseHandler.NotFound<PaginatedResult<DigitalContentDTO>>("No Digital Content Found!");
            }

            var cacheKey = CacheKeys.DigitalContent.Paginated(pageNumber, pageSize);

            var paginatedResult = await _cacheService.GetOrCreateAsync(cacheKey,
                    async cancellationToken =>
                    {
                        // 1. Project entities into DTOs.
                        var projectedQuery = _mapper.ProjectTo<DigitalContentDTO>(digitalContent);

                        // 2. Apply pagination.
                        var result = await projectedQuery.ToPaginatedListAsync(pageNumber, pageSize);

                        // 3. Retrieve images for the current page.
                        if (result.Data is not null && result.Data.Any())
                        {
                            var contentIds = result.Data.Select(data => data.Id).ToList();

                            var resultsImages = await _imagesRepository.GetImagesByOwnersIds(contentIds, ImageOwnerType.DigitalContent);

                            // 4. Attach images to their DTOs.
                            foreach (var content in result.Data)
                            {
                                var images = resultsImages.GetValueOrDefault(content.Id) ?? Enumerable.Empty<Image>();
                                content.Images = _mapper.Map<List<ImageDTO>>(images);
                            }
                        }

                        return result;
                    },

                    expiration: CachePolicies.Medium,

                    tags: ["digital-content"],

                    cancellationToken: CancellationToken.None
                );

            // 5. Preserve the original NotFound response.
            if (paginatedResult.Data is null || !paginatedResult.Data.Any())
            {
                return _responseHandler.NotFound<PaginatedResult<DigitalContentDTO>>("No Digital Content Found!");
            }

            return _responseHandler.Success(paginatedResult, "retrived Succesfully!");
        }
    }
}
