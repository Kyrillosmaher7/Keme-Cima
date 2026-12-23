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
        public async Task<Response<CelebirtyAwardDTO>> UpdateCelebirtyAwardAsync(UpdateCelebirtyAwardDTO awardDTO)
                            {
                                if (awardDTO is null)
                                {

                                    return _responseHandler.BadRequest<CelebirtyAwardDTO>(" Updated Award DTO can not be null");

                                }

                                var award = await _awardRepository.GetByIdAsync(awardDTO.Id, true);
                                if (award == null)
                                {
                                    return _responseHandler.NotFound<CelebirtyAwardDTO>("award not found.");
                                }
                                _mapper.Map(awardDTO, award);
                                try
                                {
                                    // Begin transaction
                                    await using var transaction = await _awardRepository.BeginTransactionAsync();
                                    if (awardDTO.Poster is not null)
                                    {
                                        // If a new poster is provided, delete the old one if it exists
                                        var deleteImage = await _imageRepository.GetByIdAsync(award.Id, true);
                                        if (deleteImage != null)
                                        {
                                            var result = await _imageUploaderService.DeleteImageByUrlAsync(deleteImage.Url);
                                            if (!result)
                                            {
                                                await transaction.RollbackAsync();
                                                return _responseHandler.BadRequest<CelebirtyAwardDTO>(null, "Failed to delete old Poster.");
                                            }
                                            await _imageRepository.DeleteAsync(deleteImage);
                                        }
                                        // Upload primary image
                                        var PosterResult = await _imageUploaderService.UploadImageAsync(
                                            awardDTO.Poster,
                                            ImageFolder.DigitalContentsImages);

                                        if (PosterResult.Error is not null)
                                        {
                                            await transaction.RollbackAsync();
                                            return _responseHandler.BadRequest<CelebirtyAwardDTO>(null, "Failed to upload primary Poster.");
                                        }
                                        // Create image record
                                        var Poster = new Image
                                        {
                                            IsPrimary = true,
                                            Url = PosterResult.Url.ToString()
                                        };
                                        var createdPoster = await _imageRepository.AddAsync(Poster);

                                        if (createdPoster == null)
                                        {
                                            return _responseHandler.Failed<CelebirtyAwardDTO>("Failed to Save award poster.");
                                        }
                                        award.ImageId = createdPoster.Id;

                                    }


                                    await _awardRepository.UpdateAsync(award);

                                    await _awardRepository.CommitAsync();
                                    var createdAward = await _awardRepository.GetByIdAsync(award.Id, false);
                                    return _responseHandler.Success(_mapper.Map<CelebirtyAwardDTO>(createdAward), "Award created successfully.");

                                }
                                catch (Exception ex)
                                {
                                    // Handle exceptions and rollback transaction
                                    await _awardRepository.RollBackAsync();
                                    return _responseHandler.Failed<CelebirtyAwardDTO>($"An error occurred while creating the Award: {ex.Message}");
                                }
                            }
    }
}
