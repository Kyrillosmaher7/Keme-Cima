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
        public async Task<Response<bool>> DeleteCrewMemberFromDigitalContentAsync(DeleteCrewMemberFromDigitalContentCastRequest request)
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
                                    return _responseHandler.BadRequest<bool>("Invalid Crew Member ID.");
                                }
                                // Crew? crew = await _digitalContentRepository.GetCrewAsync(request.CrewId, true);
                                // if (crew == null)
                                // {
                                //     return _responseHandler.BadRequest<bool>("Crew Member does not exist.");
                                // }

                                // var digtialContent = await _digitalContentRepository.GetDigitalContentByIdAsync(request.DigitalContentId);
                                // if (digtialContent == null)
                                // {
                                //     return _responseHandler.BadRequest<bool>("Digital content not found.");
                                // }
                                // if (!digtialContent.WorksOn.Any(mc => mc.CrewId == request.CrewId))
                                // {
                                //     return _responseHandler.BadRequest<bool>("Crew Member is not part of the digital content Crew.");
                                // }
                                // var crewdc = digtialContent.WorksOn.FirstOrDefault(mc => mc.CrewId == request.CrewId);
                                // digtialContent.WorksOn.Remove(crewdc);
                                // await _digitalContentRepository.SaveChangesAsync();
                                return _responseHandler.Success(true, "Crew Member removed from digital content  successfully.");
                            }
    }
}
