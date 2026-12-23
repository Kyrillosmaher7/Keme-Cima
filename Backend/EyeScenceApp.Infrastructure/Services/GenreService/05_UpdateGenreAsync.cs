using AutoMapper;
using EyeScenceApp.Application.Bases;
using EyeScenceApp.Application.DTOs.Genres;
using EyeScenceApp.Application.IServices;
using EyeScenceApp.Domain.Entities;
using EyeScenceApp.Domain.Enums;
using EyeScenceApp.Domain.RepositoriesInterfaces;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EyeScenceApp.Infrastructure.Services
{
    public partial class GenreService : IGenreService
    {
        public async Task<Response<bool>> UpdateGenreAsync(UpdateGenreDTO dto)
                            {
                                if (dto == null || dto.Id <= 0)
                                    return _responseHandler.BadRequest<bool>("Invalid genre data.");

                                var existingGenre = await _genreRepository.GetByIdAsync(dto.Id, true);
                                if (existingGenre == null)
                                    return _responseHandler.BadRequest<bool>("Genre not found.");

                                await using var transaction = await _genreRepository.BeginTransactionAsync();

                                try
                                {

                                    _mapper.Map(dto, existingGenre);
                                    await _genreRepository.UpdateAsync(existingGenre);


                                    // if (dto.Poster != null)
                                    // {
                                    //     var imageResult = await _imageUploader.UploadImageAsync(dto.Poster, ImageFolder.Genres);
                                    //     if (imageResult.Error != null)
                                    //     {
                                    //         await transaction.RollbackAsync();
                                    //         return _responseHandler.BadRequest<bool>(false, "Failed to upload new image.");
                                    //     }
                                    //     // Delete the iamge From Server
                                    //     await _imageUploader.DeleteImageByUrlAsync(existingGenre.Image.Url);
                                    //     // Delete existing  image for this genre from DB
                                    //     await _imageRepository.DeleteAsync(existingGenre.Image);



                                    //     // Add the new image
                                    //     var newImage = new Image
                                    //     {
                                    //         IsPrimary = true,
                                    //         Url = imageResult.Url.ToString()
                                    //     };
                                    //     await _imageRepository.AddAsync(newImage);
                                    // }

                                    await transaction.CommitAsync();
                                    return _responseHandler.Success(true, "Genre updated successfully.");
                                }
                                catch (Exception ex)
                                {
                                    await transaction.RollbackAsync();
                                    return _responseHandler.BadRequest(false, "An error occurred while updating the genre.");
                                }
                            }
    }
}
