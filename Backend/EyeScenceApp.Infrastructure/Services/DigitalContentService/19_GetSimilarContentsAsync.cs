using AutoMapper;
using EyeScenceApp.Application.Bases;
using EyeScenceApp.Application.Common.Caching;
using EyeScenceApp.Application.DTOs.DigitalContent;
using EyeScenceApp.Application.DTOs.Images;
using EyeScenceApp.Application.Features.SimilaritySearch.Interfaces;
using EyeScenceApp.Application.IServices;
using EyeScenceApp.Domain.Entities;
using EyeScenceApp.Domain.Enums;
using EyeScenceApp.Domain.FiltrationTools;
using EyeScenceApp.Domain.RepositoriesInterfaces;
using EyeScenceApp.Domain.Wrappers;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EyeScenceApp.Infrastructure.Services
{
    public partial class DigitalContentService : IDigitalContentService
    {
        public async Task<Response<IEnumerable<DigitalContentDTO>>> GetSimilarContentsAsync(Guid DigitalContentId, int limit = 20)
        {
            if (DigitalContentId == Guid.Empty)
                return _responseHandler.BadRequest<IEnumerable<DigitalContentDTO>>("Digital content id cannot be empty.");

            if (limit < 1 || limit > 50)
                return _responseHandler.BadRequest<IEnumerable<DigitalContentDTO>>("Search limit must be between 1 and 50.");

            var cacheKey = $"{CacheKeys.DigitalContent.Similar(DigitalContentId)}:limit:{limit}";

            var dtos = await _cacheService.GetOrCreateAsync<List<DigitalContentDTO>>(
                cacheKey,
                async cancellationToken =>
                {
                    // 1. Get similar content IDs from Qdrant.
                    var similarityResults = await _digitalContentSimilaritySearchService
                        .GetSimilarContentAsync(DigitalContentId, limit);

                    if (similarityResults is null)
                        return new List<DigitalContentDTO>();

                    var similarContentIds = similarityResults
                        .Select(result => result.DigitalContentId)
                        .ToList();

                    if (similarContentIds.Count == 0)
                        return new List<DigitalContentDTO>();

                    // 2. Retrieve the actual content records from SQL Server.
                    var digitalContents = await _digitalContentRepository
                        .GetByIdsAsync(similarContentIds);

                    if (digitalContents is null)
                        return new List<DigitalContentDTO>();

                    // 3. Preserve Qdrant's similarity ranking.
                    var contentsDictionary = digitalContents
                        .ToDictionary(content => content.Id);

                    var orderedContents = similarContentIds
                        .Where(id => contentsDictionary.ContainsKey(id))
                        .Select(id => contentsDictionary[id])
                        .ToList();

                    // 4. Map content entities to DTOs.
                    var results = _mapper.Map<List<DigitalContentDTO>>(orderedContents);

                    // 5. Retrieve images for all returned contents.
                    var resultsImages = await _imagesRepository.GetImagesByOwnersIds(
                        orderedContents.Select(content => content.Id).ToList(),
                        ImageOwnerType.DigitalContent);

                    // 6. Attach images to their corresponding DTOs.
                    foreach (var content in results)
                    {
                        var images = resultsImages.GetValueOrDefault(content.Id)
                            ?? Enumerable.Empty<Image>();

                        content.Images = _mapper.Map<List<ImageDTO>>(images);
                    }

                    return results;
                },
                expiration: CachePolicies.Medium,
                tags: ["digital-content", "digital-content:similarity"],
                cancellationToken: CancellationToken.None
            );

            if (dtos.Count == 0)
            {
                return _responseHandler.Success<IEnumerable<DigitalContentDTO>>(null, "No Result Found!");
            }

            return _responseHandler.Success<IEnumerable<DigitalContentDTO>>(dtos);
        }
    }
}
