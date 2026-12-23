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
        public async Task<Response<bool>> CreateGenreAsync(CreateGenreDTO dto)
                            {
                                if (dto == null)
                                    return _responseHandler.BadRequest<bool>("Genre data cannot be null.");

                                await using var transaction = await _genreRepository.BeginTransactionAsync();

                                try
                                {
                                    var genre = _mapper.Map<Genre>(dto);


                                    // var imageResult = await _imageUploader.UploadImageAsync(dto.Poster, ImageFolder.Genres);
                                    // if (imageResult.Error != null)
                                    // {
                                    //     await transaction.RollbackAsync();
                                    //     return _responseHandler.BadRequest<bool>(false, "Failed to upload image.");
                                    // }

                                    // var image = new Image
                                    // {
                                    //     IsPrimary = true,
                                    //     Url = imageResult.Url.ToString()
                                    // };

                                    // var insertedImage =await _imageRepository.AddAsync(image);
                                    // genre.ImageId = insertedImage.Id;
                                    await _genreRepository.AddAsync(genre);
                                    await transaction.CommitAsync();

                                    return _responseHandler.Success(true, "Genre created successfully.");
                                }
                                catch (Exception ex)
                                {
                                    await transaction.RollbackAsync();
                                    // TODO: Log the error (ex)
                                    return _responseHandler.BadRequest(false, "An error occurred while creating the genre.");
                                }
                            }
    }
}
