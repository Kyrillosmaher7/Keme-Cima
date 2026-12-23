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
        public async Task<Response<DigitalContentAwardDTO>> UpdateDigitalContentAwardAsync(UpdateDigitalContentAwardDTO awardDTO)
                            {
                                if (awardDTO is null)
                                {
                                    return _responseHandler.BadRequest<DigitalContentAwardDTO>("Updated Award DTO cannot be null");
                                }

                                var award = await _awardRepository.GetDigitalContentAwardByIdAsync(awardDTO.Id, true);
                                if (award == null)
                                {
                                    return _responseHandler.NotFound<DigitalContentAwardDTO>("Award not found.");
                                }
                                _mapper.Map(awardDTO, award);
                                try
                                {
                                    await using var transaction = await _awardRepository.BeginTransactionAsync();

                                    if (awardDTO.Poster is not null)
                                    {
                                        var oldImage = await _imageRepository.GetByIdAsync((Guid)award.ImageId, true);
                                        if (oldImage != null)
                                        {
                                            var deleteResult = await _imageUploaderService.DeleteImageByUrlAsync(oldImage.Url);
                                            if (!deleteResult)
                                            {
                                                await transaction.RollbackAsync();
                                                return _responseHandler.BadRequest<DigitalContentAwardDTO>(null, "Failed to delete old poster.");
                                            }
                                            await _imageRepository.DeleteAsync(oldImage);
                                        }

                                        var posterResult = await _imageUploaderService.UploadImageAsync(
                                            awardDTO.Poster,
                                            ImageFolder.DigitalContentsImages);

                                        if (posterResult.Error is not null)
                                        {
                                            await transaction.RollbackAsync();
                                            return _responseHandler.BadRequest<DigitalContentAwardDTO>(null, "Failed to upload primary poster.");
                                        }

                                        var poster = new Image
                                        {
                                            IsPrimary = true,
                                            Url = posterResult.Url.ToString()
                                        };
                                        var createdPoster = await _imageRepository.AddAsync(poster);
                                        if (createdPoster == null)
                                        {
                                            await transaction.RollbackAsync();
                                            return _responseHandler.Failed<DigitalContentAwardDTO>("Failed to save award poster.");
                                        }

                                        award.ImageId = createdPoster.Id;
                                    }

                                    await _awardRepository.UpdateAsync(award);
                                    await _awardRepository.CommitAsync();
                                    var updatedAward = await _awardRepository.GetByIdAsync(award.Id, false);
                                    return _responseHandler.Success(_mapper.Map<DigitalContentAwardDTO>(updatedAward), "Award updated successfully.");
                                }
                                catch (Exception ex)
                                {
                                    await _awardRepository.RollBackAsync();
                                    return _responseHandler.Failed<DigitalContentAwardDTO>($"An error occurred while updating the award: {ex.Message}");
                                }
                            }
    }
}
