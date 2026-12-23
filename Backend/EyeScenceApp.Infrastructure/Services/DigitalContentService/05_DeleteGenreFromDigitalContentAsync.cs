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
        public async Task<Response<bool>> DeleteGenreFromDigitalContentAsync(DeleteGenreFromDigitalContentRequest request)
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
                                    return _responseHandler.BadRequest<bool>("genre does not exist.");
                                }

                                var digtialContent = await _digitalContentRepository.GetDigitalContentByIdAsync(request.DigitalContentId);
                                if (digtialContent == null)
                                {
                                    return _responseHandler.BadRequest<bool>("Digital content not found.");
                                }
                                if (!digtialContent.Genres.Any(mc => mc.Genre.Id == request.GenreId))
                                {
                                    return _responseHandler.BadRequest<bool>("Genre is part of the digital content genres.");
                                }
                                // Remove the genre from the digital content genres
                                var DCg = digtialContent.Genres.FirstOrDefault(mc => mc.Genre.Id == request.GenreId);
                                digtialContent.Genres.Remove(DCg);
                                await _digitalContentRepository.SaveChangesAsync();
                                return _responseHandler.Success(true, "genre removed from digital content Genres successfully.");
                            }
    }
}
