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
        public async Task<Response<PaginatedResult<DigitalContentDTO>>> GetForUserDigitalContentAsync(string userId, int pageNumber = 1, int pageSize = 20)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return _responseHandler.BadRequest<PaginatedResult<DigitalContentDTO>>("User ID is invalid.");

            if (pageNumber < 1 || pageSize < 1 || pageSize > 100)
                return _responseHandler.BadRequest<PaginatedResult<DigitalContentDTO>>("Pagination Request is Invalid.");

            var rankedIds = await _recommendationService.GetRecommendedIdsAsync(userId);

            // long arithmetic: a huge page number must not overflow back to page one
            var pageIds = rankedIds
                .Skip((int)Math.Min((pageNumber - 1L) * pageSize, int.MaxValue))
                .Take(pageSize)
                .ToList();

            var contents = (await _digitalContentRepository.GetByIdsAsync(pageIds)).ToDictionary(x => x.Id);
            var ordered = pageIds.Where(contents.ContainsKey).Select(id => contents[id]).ToList();
            var results = _mapper.Map<List<DigitalContentDTO>>(ordered);

            var images = await _imagesRepository.GetImagesByOwnersIds(pageIds, ImageOwnerType.DigitalContent);
            foreach (var content in results)
            {
                content.Images = _mapper.Map<List<ImageDTO>>(
                    images.GetValueOrDefault(content.Id) ?? new List<Image>());
            }

            var page = PaginatedResult<DigitalContentDTO>.Success(results, rankedIds.Count, pageNumber, pageSize);
            return _responseHandler.Success(page, "Retrieved Successfully!");
        }
    }
}
