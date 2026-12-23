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
        public async Task<Response<bool>> DeleteAwardFromDigitalContentAsync(DeleteAwardFromDigitalContentRequest request)
                            {
                                if (request == null)
                                {
                                    return _responseHandler.BadRequest<bool>("Request cannot be null.");
                                }

                                if (request.DigitalContentId == Guid.Empty)
                                {
                                    return _responseHandler.BadRequest<bool>("Digital content ID cannot be empty.");
                                }

                                if (request.AwardId == Guid.Empty)
                                {
                                    return _responseHandler.BadRequest<bool>("Invalid Award ID.");
                                }
                                if (request.Year < 1900 || request.Year > DateTime.UtcNow.Year)
                                {
                                    return _responseHandler.BadRequest<bool>("Invalid Year.");
                                }

                                var Award = await _awardRepository.GetByIdAsync(request.AwardId, true);

                                if (Award is null)
                                {
                                    return _responseHandler.BadRequest<bool>(" Award is Not Exist ");
                                }
                                var DigitalContent = await _digitalContentRepository.GetByIdAsync(request.DigitalContentId, true);
                                if (DigitalContent is null)
                                {
                                    return _responseHandler.BadRequest<bool>(" Digital Content is Not Exist ");
                                }

                                var result = await _awardRepository.RemoveAwardFromDigitalContentAsync(request.AwardId, request.DigitalContentId, request.Year);

                                if (result)
                                    return _responseHandler.Created<bool>(result, "Award Removed From Digital Content SuccessFully");
                                return _responseHandler.Failed<bool>("Failed To Remove Award From Digital Content SuccessFully");
                            }
    }
}
