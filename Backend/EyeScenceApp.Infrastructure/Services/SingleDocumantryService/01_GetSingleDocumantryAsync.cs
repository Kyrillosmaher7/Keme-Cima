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
        public async Task<Response<DocumantaryDTO>> GetSingleDocumantryAsync(Guid documantryId)
                            {
                                if (documantryId == Guid.Empty)
                                {
                                    return _responseHandler.BadRequest<DocumantaryDTO>("Documentary ID cannot be empty.");
                                }
                                var documantry = await _singleDocumentaryRepository.GetByIdAsync(documantryId, false);
                                if (documantry == null)
                                {
                                    return _responseHandler.NotFound<DocumantaryDTO>("Documentary not found.");
                                }
                                var documantaryDTO = _mapper.Map<DocumantaryDTO>(documantry);
                                var images = await _imageRepository.GetImagesByOwnerId(documantryId, ImageOwnerType.DigitalContent);
                                documantaryDTO.Images = _mapper.Map<IEnumerable<ImageDTO>>(images);
                                return _responseHandler.Success(documantaryDTO, "Documentary retrieved successfully.");
                            }
    }
}
