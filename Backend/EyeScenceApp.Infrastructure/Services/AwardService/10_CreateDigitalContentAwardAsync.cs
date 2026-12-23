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
        public async Task<Response<DigitalContentAwardDTO>> CreateDigitalContentAwardAsync(CreateDigitalContentAwardDTO awardDTO)
                            {
                                if (awardDTO is null)
                                {
                                    return _responseHandler.BadRequest<DigitalContentAwardDTO>("Create Award DTO can not be null");

                                }
                                try
                                {
                                    var award = _mapper.Map<DigitalContentAward>(awardDTO);
                                    // Begin transaction
                                    await using var transaction = await _awardRepository.BeginTransactionAsync();

                                    try
                                    {
                                        // Upload primary image
                                        var PosterResult = await _imageUploaderService.UploadImageAsync(
                                        awardDTO.Poster,
                                        ImageFolder.DigitalContentsImages);

                                        if (PosterResult.Error is not null)
                                        {
                                            await transaction.RollbackAsync();
                                            return _responseHandler.BadRequest<DigitalContentAwardDTO>(null, "Failed to upload primary Poster.");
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
                                            return _responseHandler.Failed<DigitalContentAwardDTO>("Failed to Save Award poster.");
                                        }
                                        award.ImageId = createdPoster.Id;
                                        var createdAward = await _awardRepository.AddAsync(award);

                                        if (createdAward == null)
                                        {
                                            return _responseHandler.Failed<DigitalContentAwardDTO>("Failed to create Award.");
                                        }

                                        await _awardRepository.CommitAsync();
                                        return _responseHandler.Created(_mapper.Map<DigitalContentAwardDTO>(createdAward), "Award created successfully.");

                                    }
                                    catch (Exception ex)
                                    {
                                        // Handle exceptions and rollback transaction
                                        await _awardRepository.RollBackAsync();
                                        return _responseHandler.Failed<DigitalContentAwardDTO>($"An error occurred while creating the Award: {ex.Message}");
                                    }
                                }
                                catch (Exception ex)
                                {
                                    return _responseHandler.BadRequest<DigitalContentAwardDTO>(null, "An error occurred while starting the transaction.");
                                }
                            }
    }
}
