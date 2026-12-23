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
        public async Task<Response<bool>> AddGenreToDigitalContentAsync(AddGenreToDigitalContentRequest request)
                            {
                                if (request == null)
                                {
                                    return _responseHandler.BadRequest<bool>("Request cannot be null.");
                                }

                                if (request.DigitalContentId == Guid.Empty)
                                {
                                    return _responseHandler.BadRequest<bool>("Digital content ID cannot be empty.");
                                }

                                if (request.GenreId <= 0)
                                {
                                    return _responseHandler.BadRequest<bool>("Invalid genre ID.");
                                }

                                var ExistDigitalContent = await _digitalContentRepository.IsDigitalContentExist(request.DigitalContentId);
                                if (!ExistDigitalContent)
                                {
                                    return _responseHandler.BadRequest<bool>("Digital content does not exist.");
                                }
                                Genre genre = await _genreRepository.GetByIdAsync(request.GenreId, true);
                                if (genre == null)
                                {
                                    return _responseHandler.BadRequest<bool>("Genre does not exist.");
                                }
                                DigitalContentGenres DGg = new DigitalContentGenres
                                {
                                    DigitalContentId = request.DigitalContentId,
                                    GenreId = request.GenreId
                                };
                                var digtialContent = await _digitalContentRepository.GetDigitalContentByIdAsync(request.DigitalContentId);
                                if (digtialContent is not null)
                                {
                                    digtialContent.Genres.Add(DGg);
                                    await _digitalContentRepository.SaveChangesAsync();
                                    return _responseHandler.Success(true, "Genre added to digital content successfully.");
                                }
                                return _responseHandler.BadRequest<bool>("Digital content not found.");
                            }
    }
}
