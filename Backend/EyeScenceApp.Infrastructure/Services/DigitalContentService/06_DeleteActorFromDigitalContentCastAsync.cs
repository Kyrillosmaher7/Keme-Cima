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
        public async Task<Response<bool>> DeleteActorFromDigitalContentCastAsync(DeleteActorFromDigitalContentCastRequest request)
                            {
                                if (request == null)
                                {
                                    return _responseHandler.BadRequest<bool>("Request cannot be null.");
                                }

                                if (request.DigitalContentId == Guid.Empty)
                                {
                                    return _responseHandler.BadRequest<bool>("Digital content ID cannot be empty.");
                                }

                                if (request.ActorId == Guid.Empty)
                                {
                                    return _responseHandler.BadRequest<bool>("Invalid Actor ID.");
                                }

                                var ExistDigitalContent = await _digitalContentRepository.IsDigitalContentExist(request.DigitalContentId);
                                if (!ExistDigitalContent)
                                {
                                    return _responseHandler.BadRequest<bool>("Digital content does not exist.");
                                }
                                // Actor actor = await _celebirtyRepository.GetByIdAsync(request.ActorId, true);
                                // if (actor == null)
                                // {
                                //     return _responseHandler.BadRequest<bool>("Actor does not exist.");
                                // }

                                // var digtialContent = await _digitalContentRepository.GetDigitalContentByIdAsync(request.DigitalContentId);
                                // if (digtialContent == null)
                                // {
                                //     return _responseHandler.BadRequest<bool>("Digital content not found.");
                                // }
                                // if (!digtialContent.MovieCasts.Any(mc => mc.ActorId == request.ActorId))
                                // {
                                //     return _responseHandler.BadRequest<bool>("Actor is not part of the digital content cast.");
                                // }
                                // // Remove the actor from the digital content cast
                                // var movieCast = digtialContent.MovieCasts.FirstOrDefault(mc => mc.ActorId == request.ActorId);
                                // digtialContent.MovieCasts.Remove(movieCast);
                                // await _digitalContentRepository.SaveChangesAsync();
                                return _responseHandler.Success(true, "Actor removed from digital content cast successfully.");
                            }
    }
}
