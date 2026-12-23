using AutoMapper;
using EyeScenceApp.Application.Bases;
using EyeScenceApp.Application.DTOs.Crew.Base;
using EyeScenceApp.Application.DTOs.Images;
using EyeScenceApp.Application.DTOs.Movies;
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
    public partial class MovieService : IMovieService
    {
        public async Task<Response<IEnumerable<MovieDTO>>> SearchMoviesByTiltle(string title)
                            {
                                Expression<Func<Movie, bool>> searchPredicate = sd => sd.Title.Contains(title) || sd.ShortDescription.Contains(title);

                                Expression<Func<Movie, double>> orderBy = sd => sd.Rate; // default ordering

                                bool ascending = false;
                                var movies = await _movieRepository.FilterListAsync(orderBy, searchPredicate, ascending);
                                if (movies == null || !movies.Any())
                                {
                                    return _responseHandler.NotFound<IEnumerable<MovieDTO>>($"No Movies found contains title : {title}.");
                                }
                                var movieDTOs = _mapper.Map<IEnumerable<MovieDTO>>(movies);
                                var resultsImages = await _imageRepository.GetImagesByOwnersIds(movieDTOs.Select(data => data.Id).ToList(), ImageOwnerType.DigitalContent);
                                foreach (var content in movieDTOs)
                                {
                                    var images = resultsImages.GetValueOrDefault(content.Id)
                                                 ?? Enumerable.Empty<Image>();

                                    content.Images = _mapper.Map<List<ImageDTO>>(images);
                                }
                                return _responseHandler.Success(movieDTOs, $"Movies contains {title} retrieved successfully.");
                            }
    }
}
