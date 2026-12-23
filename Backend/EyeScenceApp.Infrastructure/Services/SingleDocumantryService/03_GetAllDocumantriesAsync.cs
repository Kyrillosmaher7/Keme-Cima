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
        public async Task<Response<PaginatedResult<DocumantaryDTO>>> GetAllDocumantriesAsync(int pageNumber =1 , int pageSize = 20)
                            {

                                if (pageNumber <= 0 || pageSize <= 0)
                                {
                                    return _responseHandler.BadRequest<PaginatedResult<DocumantaryDTO>>("Pagination Request is Invalid");
                                }
                                var documantries = _singleDocumentaryRepository.GetSingleDocumentaries();

                                if (documantries is null || documantries.IsNullOrEmpty())
                                {
                                    return _responseHandler.NotFound<PaginatedResult<DocumantaryDTO>>("No Digital Content Found!");
                                }
                                var projectedQuery = _mapper.ProjectTo<DocumantaryDTO>(documantries);
                                var paginatedResult = await projectedQuery.ToPaginatedListAsync(pageNumber, pageSize);
                                var resultsImages = await _imageRepository.GetImagesByOwnersIds(paginatedResult.Data.Select(data => data.Id).ToList(), ImageOwnerType.DigitalContent);
                                foreach (var content in paginatedResult.Data)
                                {
                                    var images = resultsImages.GetValueOrDefault(content.Id)
                                                 ?? Enumerable.Empty<Image>();

                                    content.Images = _mapper.Map<List<ImageDTO>>(images);
                                }
                                return _responseHandler.Success(paginatedResult, "retrived Succesfully!");
                            }
    }
}
