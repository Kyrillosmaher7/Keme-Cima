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
        public async Task<Response<bool>> DeleteSingleDocumantryAsync(Guid documantryId)
                            {
                                if (documantryId == Guid.Empty)
                                {
                                    return _responseHandler.BadRequest<bool>("Documantry ID cannot be empty.");
                                }
                                var documentary = await _singleDocumentaryRepository.GetByIdAsync(documantryId, false);
                                if (documentary == null)
                                {
                                    return _responseHandler.NotFound<bool>($"Documentary with ID {documantryId} not found.");
                                }
                                var image = await _imageRepository.GetByIdAsync((Guid)documentary.PosterId, false);
                                if (image != null)
                                {
                                    var deleteResult = await _imageUploader.DeleteImageAsync(image.Url);
                                    if (!deleteResult)
                                    {
                                        return _responseHandler.Failed<bool>("Failed to delete movie poster image.");
                                    }
                                    else
                                    {
                                        await _imageRepository.DeleteAsync(image);
                                        await _singleDocumentaryRepository.DeleteAsync(documentary);
                                        return _responseHandler.Success(true, "Documentary deleted successfully.");
                                    }
                                }
                                else
                                {
                                    await _singleDocumentaryRepository.DeleteAsync(documentary);
                                    return _responseHandler.Success(true, "Movie deleted successfully ,No poster Found to deleted.");
                                }
                            }
    }
}
