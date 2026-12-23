using AutoMapper;
using CloudinaryDotNet.Actions;
using EyeScenceApp.Application.Bases;
using EyeScenceApp.Application.DTOs.ApplicationUser;
using EyeScenceApp.Application.IServices;
using EyeScenceApp.Domain.Entities;
using EyeScenceApp.Domain.RepositoriesInterfaces;
using EyeScenceApp.Domain.Wrappers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EyeScenceApp.Infrastructure.Services
{
    public partial class UserService : IUserService
    {
        public async Task<Response<PaginatedResult<UserDTO>>> GetAllApplicationUsersAsync(int pageNumber = 1, int pageSize = 20)
                            {
                                var users = _ApplicationUserRepository.GetAllApplicationUsersAsync();

                                if (users is null || users.IsNullOrEmpty())
                                {
                                    return _responseHandler.NotFound<PaginatedResult<UserDTO>>("No Digital Content Found!");
                                }
                                var projectedQuery = _mapper.ProjectTo<UserDTO>(users);
                                var paginatedResult = await projectedQuery.ToPaginatedListAsync(pageNumber, pageSize);

                                return _responseHandler.Success<PaginatedResult<UserDTO>>(paginatedResult);
                            }
    }
}
