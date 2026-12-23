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
        public async Task<Response<DocumantaryDTO>> CreateSingleDocumantryAsync(CreateDocumantryDTO createDocumantaryDTO)
                            {
                                if (createDocumantaryDTO is null)
                                {
                                    return _responseHandler.BadRequest<DocumantaryDTO>("createDocumantaryDTO can not be null");

                                }



                                try
                                {
                                    var documantary = _mapper.Map<SingleDocumentary>(createDocumantaryDTO);
                                    // Begin transaction
                                    await using var transaction = await _singleDocumentaryRepository.BeginTransactionAsync();

                                    try
                                    {
                                        // Upload primary image
                                        var PosterResult = await _imageUploader.UploadImageAsync(
                                        createDocumantaryDTO.Poster,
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
                                        var createdDocumantary = await _singleDocumentaryRepository.AddAsync(documantary);

                                        if (createdDocumantary == null)
                                        {
                                            return _responseHandler.Failed<DocumantaryDTO>("Failed to create documentary.");
                                        }

                                        await _singleDocumentaryRepository.CommitAsync();
                                        return _responseHandler.Created(_mapper.Map<DocumantaryDTO>(createdDocumantary), "Documentary created successfully.");

                                    }
                                    catch (Exception ex)
                                    {
                                        // Handle exceptions and rollback transaction
                                        await _singleDocumentaryRepository.RollBackAsync();
                                        return _responseHandler.Failed<DocumantaryDTO>($"An error occurred while creating the documentary: {ex.Message}");
                                    }
                                }
                                catch (Exception ex)
                                {
                                    return _responseHandler.BadRequest<DocumantaryDTO>(null, "An error occurred while starting the transaction.");
                                }
                            }
    }
}
