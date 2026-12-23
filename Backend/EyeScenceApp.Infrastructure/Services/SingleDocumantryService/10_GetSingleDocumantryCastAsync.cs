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
        public async Task<Response<IEnumerable<CelebirtyBaseDTO>>> GetSingleDocumantryCastAsync(Guid DocumantryId)
                            {
                                if (DocumantryId == Guid.Empty)
                                {
                                    return _responseHandler.BadRequest<IEnumerable<CelebirtyBaseDTO>>("Documantry Id Not Valid");
                                }
                                var ExistMovie = await _singleDocumentaryRepository.GetByIdAsync(DocumantryId, false);
                                if (ExistMovie == null)
                                {
                                    return _responseHandler.NotFound<IEnumerable<CelebirtyBaseDTO>>($"Documantry with ID {DocumantryId} not found.");
                                }
                                // var actors = await _castRepository.GetActorsByDocumantaryIdAsync(DocumantryId);
                                // if (actors == null || !actors.Any())
                                // {
                                //     return _responseHandler.NotFound<IEnumerable<CelebirtyBaseDTO>>($"No cast found for Documantry with ID {DocumantryId}.");
                                // }
                                var actors = null as IEnumerable<CelebirtyBaseDTO>;
                                var actorDTOs = _mapper.Map<IEnumerable<CelebirtyBaseDTO>>(actors);
                                return _responseHandler.Success(actorDTOs, $"Cast for Documantry with ID {DocumantryId} retrieved successfully.");
                            }
    }
}
