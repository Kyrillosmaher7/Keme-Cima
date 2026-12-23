using AutoMapper;
using EyeScenceApp.Application.Bases;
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
        public async Task<Response<IEnumerable<DigitalContentDTO>>> SemanticSearchInContentsAsync(string query, int limit = 20)
                            {
                                if (string.IsNullOrEmpty(query))
                                    return _responseHandler.BadRequest<IEnumerable<DigitalContentDTO>>("Query cannot be empty.");
                                if (limit < 1 || limit > 50)
                                    return _responseHandler.BadRequest<IEnumerable<DigitalContentDTO>>("Search limit must be between 1 and 50 .");
                                var SearchResult = await _digitalContentSimilaritySearchService.SearchAsync(query, limit);
                                if (SearchResult is null || SearchResult.Count() == 0)
                                {
                                    return _responseHandler.Success<IEnumerable<DigitalContentDTO>>(null, "No Result Founded !.");
                                }
                                var ids = SearchResult.Select(res => res.DigitalContentId).ToList();
                                var digitalContents = await _digitalContentRepository.GetByIdsAsync(ids);
                                var dtos = _mapper.Map<IEnumerable<DigitalContentDTO>>(digitalContents);
                                var resultsImages = await _imagesRepository.GetImagesByOwnersIds(digitalContents.Select(data => data.Id).ToList(), ImageOwnerType.DigitalContent);
                                foreach (var content in dtos)
                                {
                                    var images = resultsImages.GetValueOrDefault(content.Id) ?? Enumerable.Empty<Image>();

                                    content.Images = _mapper.Map<List<ImageDTO>>(images);
                                }
                                return _responseHandler.Success(dtos);
                            }
    }
}
