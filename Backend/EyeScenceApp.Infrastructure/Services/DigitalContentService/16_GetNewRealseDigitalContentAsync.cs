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
        public async Task<Response<PaginatedResult<DigitalContentDTO>>> GetNewRealseDigitalContentAsync(int pageNumber = 1, int pageSize = 20)
                            {
                                if (pageNumber <= 0 || pageSize <= 0)
                                {
                                    return _responseHandler.BadRequest<PaginatedResult<DigitalContentDTO>>(
                                        "Pagination Request is Invalid.");
                                }

                                var digitalContent = _digitalContentRepository.GetNewReleaseDigitalContent();

                                if (digitalContent is null)
                                {
                                    return _responseHandler.NotFound<PaginatedResult<DigitalContentDTO>>(
                                        "No Digital Content Found!");
                                }

                                var projectedQuery = _mapper.ProjectTo<DigitalContentDTO>(digitalContent);

                                var paginatedResult = await projectedQuery.ToPaginatedListAsync(pageNumber, pageSize);

                                if (paginatedResult.Data is null || !paginatedResult.Data.Any())
                                {
                                    return _responseHandler.NotFound<PaginatedResult<DigitalContentDTO>>(
                                        "No Digital Content Found!");
                                }

                                var resultsImages = await _imagesRepository.GetImagesByOwnersIds(
                                    paginatedResult.Data.Select(data => data.Id).ToList(),
                                    ImageOwnerType.DigitalContent);

                                foreach (var content in paginatedResult.Data)
                                {
                                    var images = resultsImages.GetValueOrDefault(content.Id);

                                    content.Images = _mapper.Map<IEnumerable<ImageDTO>>(images);
                                }

                                return _responseHandler.Success(paginatedResult, "Retrieved Successfully!");
                            }
    }
}
