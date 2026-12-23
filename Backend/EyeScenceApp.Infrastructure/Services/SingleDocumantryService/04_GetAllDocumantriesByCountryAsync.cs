using AutoMapper;
using EyeScenceApp.Application.Bases;
using EyeScenceApp.Application.DTOs.Crew.Base;
using EyeScenceApp.Application.DTOs.Images;
using EyeScenceApp.Application.DTOs.SingleDocumentries;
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
    public partial class SingleDocumantryService : ISingleDocumantryService
    {
        public async Task<Response<IEnumerable<DocumantaryDTO>>> GetAllDocumantriesByCountryAsync(Nationality countryName)
                            {

                                Expression<Func<SingleDocumentary, bool>> searchPredicate = sd => sd.CountryOfOrigin == countryName;

                                Expression<Func<SingleDocumentary, double>> orderBy = sd => sd.Rate; // default ordering

                                bool ascending = false;
                                var documantries = await _singleDocumentaryRepository.FilterListAsync(orderBy, searchPredicate, ascending);
                                if (documantries == null || !documantries.Any())
                                {
                                    return _responseHandler.NotFound<IEnumerable<DocumantaryDTO>>($"No documentaries found for country: {countryName}.");
                                }
                                var documantaryDTOs = _mapper.Map<IEnumerable<DocumantaryDTO>>(documantries);
                                var resultsImages = await _imageRepository.GetImagesByOwnersIds(documantaryDTOs.Select(data => data.Id).ToList(), ImageOwnerType.DigitalContent);
                                foreach (var content in documantaryDTOs)
                                {
                                    var images = resultsImages.GetValueOrDefault(content.Id)
                                                 ?? Enumerable.Empty<Image>();

                                    content.Images = _mapper.Map<List<ImageDTO>>(images);
                                }
                                return _responseHandler.Success(documantaryDTOs, $"Documentaries from {countryName} retrieved successfully.");
                            }
    }
}
