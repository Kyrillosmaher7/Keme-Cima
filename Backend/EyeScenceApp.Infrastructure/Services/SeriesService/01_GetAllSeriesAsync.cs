using AutoMapper;
using EyeScenceApp.Application.Bases;
using EyeScenceApp.Application.DTOs.EpisodeDTO;
using EyeScenceApp.Application.DTOs.Images;
using EyeScenceApp.Application.DTOs.Series;
using EyeScenceApp.Application.IServices;
using EyeScenceApp.Domain.Entities;
using EyeScenceApp.Domain.Enums;
using EyeScenceApp.Domain.RepositoriesInterfaces;
using EyeScenceApp.Domain.Wrappers;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace EyeScenceApp.Infrastructure.Services
{
    public partial class SeriesService : ISeriesService
    {
        public async Task<Response<PaginatedResult<SeriesDTO>>> GetAllSeriesAsync(int pageNumber = 1, int pageSize = 20)
                            {
                                if (pageNumber <= 0 || pageSize <= 0)
                                {
                                    return _responseHandler.BadRequest<PaginatedResult<SeriesDTO>>("Pagination Request is Invalid");
                                }
                                var seriesList =  _seriesRepository.GetAllseriesList();

                                if (seriesList is null || seriesList.IsNullOrEmpty())
                                {
                                    return _responseHandler.NotFound<PaginatedResult<SeriesDTO>>("No Digital Content Found!");
                                }
                                var projectedQuery = _mapper.ProjectTo<SeriesDTO>(seriesList);
                                var paginatedResult = await projectedQuery.ToPaginatedListAsync(pageNumber, pageSize);
                                var resultsImages = await _imageRepository.GetImagesByOwnersIds(paginatedResult.Data.Select(data => data.Id).ToList(), ImageOwnerType.DigitalContent);
                                foreach (var content in paginatedResult.Data)
                                {
                                    var images = resultsImages.GetValueOrDefault(content.Id)
                                                 ?? Enumerable.Empty<Image>();

                                    content.Images = _mapper.Map<List<ImageDTO>>(images);
                                }
                                return _responseHandler.Success(paginatedResult, "retrived Succesfully!");
                            }
    }
}
