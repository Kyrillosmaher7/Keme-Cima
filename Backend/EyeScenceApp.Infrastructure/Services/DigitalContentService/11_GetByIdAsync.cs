

using EyeScenceApp.Application.Bases;
using EyeScenceApp.Application.Common.Caching;
using EyeScenceApp.Application.DTOs.DigitalContent;
using EyeScenceApp.Application.DTOs.Images;
using EyeScenceApp.Application.IServices;
using EyeScenceApp.Domain.Enums;

namespace EyeScenceApp.Infrastructure.Services
{
    public partial class DigitalContentService : IDigitalContentService
    {
        public async Task<Response<DigitalContentDTO>> GetByIdAsync(Guid Id)
        {
            var cacheKey = CacheKeys.DigitalContent.ById(Id);

            var dto = await _cacheService.GetOrCreateAsync(cacheKey,

                async cancellationToken =>
                {
                    // 1. Retrieve content from database.
                    var digitalcontent = await _digitalContentRepository.GetDigitalContentByIdAsync(Id);

                    if (digitalcontent is null)
                    {
                        return null;
                    }

                    // 2. Map entity to DTO.
                    var result = _mapper.Map<DigitalContentDTO>( digitalcontent);

                    // 3. Retrieve content images.
                    var images = await _imagesRepository.GetImagesByOwnerId(Id, ImageOwnerType.DigitalContent);

                    // 4. Attach images to DTO.
                    result.Images =  _mapper.Map<IEnumerable<ImageDTO>>(images);

                    return result;
                },

                expiration: CachePolicies.Long,

                tags: ["digital-content"],

                cancellationToken: CancellationToken.None
            );

            if (dto is null)
            {
                return _responseHandler.NotFound<DigitalContentDTO>(  "No Digital Content Found!");
            }

            return _responseHandler.Success(dto,"retrived Succesfully!");
        }
    }
}
