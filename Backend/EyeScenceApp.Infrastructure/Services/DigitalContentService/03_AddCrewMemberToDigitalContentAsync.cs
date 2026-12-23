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
        public async Task<Response<bool>> AddCrewMemberToDigitalContentAsync(AddCrewMemberFromDigitalContentCastRequest request)
                            {
                                if (request == null)
                                {
                                    return _responseHandler.BadRequest<bool>("Request cannot be null.");
                                }

                                if (request.DigitalContentId == Guid.Empty)
                                {
                                    return _responseHandler.BadRequest<bool>("Digital content ID cannot be empty.");
                                }

                                if (request.CrewId == Guid.Empty)
                                {
                                    return _responseHandler.BadRequest<bool>("Invalid Crew ID.");
                                }

                                var ExistDigitalContent = await _digitalContentRepository.GetByIdAsync(request.DigitalContentId);
                                if (ExistDigitalContent is null)
                                {
                                    return _responseHandler.BadRequest<bool>("Digital content does not exist.");
                                }
                                // Crew? crew = await _digitalContentRepository.GetCrewAsync(request.CrewId, true);
                                // if (crew == null)
                                // {
                                //     return _responseHandler.BadRequest<bool>("Crew Member does not exist.");
                                // }
                                // var result = await _digitalContentRepository.AddToDigitalContentCrewAsync(ExistDigitalContent,crew);
                                // if (result)
                                // {
                                //     return _responseHandler.Created(true, "Crew Member added to digital content successfully.");
                                // }
                                return _responseHandler.Failed<bool>(" Failed to add Crew Member  to digital content.");
                            }
    }
}
