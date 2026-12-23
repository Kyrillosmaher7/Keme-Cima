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
        public async Task<Response<DocumantaryDTO>> UpdateSingleDocumantryAsync(UpdateDocumantryDTO updateDocumantaryDTO)
                            {
                                if (updateDocumantaryDTO is null)
                                {
                                    return _responseHandler.BadRequest<DocumantaryDTO>("createDocumantaryDTO can not be null");

                                }

                                var documantary = await _singleDocumentaryRepository.GetByIdAsync(updateDocumantaryDTO.Id, true);
                                if (documantary == null)
                                {
                                    return _responseHandler.NotFound<DocumantaryDTO>("Documentary not found.");
                                }
                                _mapper.Map(updateDocumantaryDTO, documantary);
                                try
                                {
                                    // Begin transaction
                                    await using var transaction = await _singleDocumentaryRepository.BeginTransactionAsync();
                                    if (updateDocumantaryDTO.Poster is not null)
                                    {
                                        // If a new poster is provided, delete the old one if it exists
                                        var deleteImage = await _imageRepository.GetByIdAsync(documantary.Id, true);
                                        if (deleteImage != null)
                                        {
                                            var result = await _imageUploader.DeleteImageByUrlAsync(deleteImage.Url);
                                            if (!result)
                                            {
                                                await transaction.RollbackAsync();
                                                return _responseHandler.BadRequest<DocumantaryDTO>(null, "Failed to delete old Poster.");
                                            }
                                            await _imageRepository.DeleteAsync(deleteImage);
                                        }
                                        // Upload primary image
                                        var PosterResult = await _imageUploader.UploadImageAsync(
                                            updateDocumantaryDTO.Poster,
                                            ImageFolder.DigitalContentsImages);

                                        if (PosterResult.Error is not null)
                                        {
                                            await transaction.RollbackAsync();
                                            return _responseHandler.BadRequest<DocumantaryDTO>(null, "Failed to upload primary Poster.");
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
                                            return _responseHandler.Failed<DocumantaryDTO>("Failed to Save documentary poster.");
                                        }
                                        documantary.PosterId = createdPoster.Id;

                                    }


                                    await _singleDocumentaryRepository.UpdateAsync(documantary);

                                    await _singleDocumentaryRepository.CommitAsync();
                                    var createdDocumantary = await _singleDocumentaryRepository.GetByIdAsync(documantary.Id, false);
                                    return _responseHandler.Success(_mapper.Map<DocumantaryDTO>(createdDocumantary), "Documentary created successfully.");

                                }
                                catch (Exception ex)
                                {
                                    // Handle exceptions and rollback transaction
                                    await _singleDocumentaryRepository.RollBackAsync();
                                    return _responseHandler.Failed<DocumantaryDTO>($"An error occurred while creating the documentary: {ex.Message}");
                                }
                            }
    }
}
