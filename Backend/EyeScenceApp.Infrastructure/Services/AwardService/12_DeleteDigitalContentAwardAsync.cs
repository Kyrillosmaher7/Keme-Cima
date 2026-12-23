using AutoMapper;
using EyeScenceApp.Application.Bases;
using EyeScenceApp.Application.DTOs.Awards;
using EyeScenceApp.Application.DTOs.Awards.CelebirtyAwards;
using EyeScenceApp.Application.DTOs.Awards.DigitalContentAwards;
using EyeScenceApp.Application.IServices;
using EyeScenceApp.Domain.Entities;
using EyeScenceApp.Domain.Enums;
using EyeScenceApp.Domain.RepositoriesInterfaces;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EyeScenceApp.Infrastructure.Services
{
    public partial class AwardService : IAwardService
    {
        public async Task<Response<bool>> DeleteDigitalContentAwardAsync(Guid awardId)
                            {
                                if (awardId == Guid.Empty)
                                {
                                    return _responseHandler.BadRequest<bool>("Award ID cannot be empty.");
                                }
                                var award = await _awardRepository.GetByIdAsync(awardId, false);
                                if (award == null)
                                {
                                    return _responseHandler.NotFound<bool>($"Award with ID {awardId} not found.");
                                }
                                if (award.ImageId == null)
                                {
                                    await _awardRepository.DeleteAsync(award);
                                    return _responseHandler.Success(true, "Award deleted successfully ,No poster Found to deleted.");
                                }
                                var image = await _imageRepository.GetByIdAsync((Guid)award.ImageId, false);
                                if (image != null)
                                {
                                    var deleteResult = await _imageUploaderService.DeleteImageByUrlAsync(image.Url);
                                    if (!deleteResult)
                                    {
                                        return _responseHandler.Failed<bool>("Failed to delete award poster image.");
                                    }
                                    else
                                    {
                                        await _imageRepository.DeleteAsync(image);
                                        await _awardRepository.DeleteAsync(award);
                                        return _responseHandler.Success(true, "Award deleted successfully.");
                                    }
                                }
                                else
                                {
                                    await _awardRepository.DeleteAsync(award);
                                    return _responseHandler.Success(true, "Award deleted successfully ,No poster Found to deleted.");
                                }

                            }
    }
}
