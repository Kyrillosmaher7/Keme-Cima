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
        public async Task<Response<UserDTO?>> GetApplicationUserByIdAsync(string id)
                            {
                                if (string.IsNullOrWhiteSpace(id))
                                    return _responseHandler.BadRequest<UserDTO?>("ApplicationUser ID cannot be empty");

                                var ApplicationUser = await _ApplicationUserRepository.GetByIdAsync(id, false);
                                if (ApplicationUser == null)
                                {
                                    return _responseHandler.Failed<UserDTO?>($"ApplicationUser not found with ID: {id}");
                                }
                                var user = _mapper.Map<UserDTO>(ApplicationUser);
                                return _responseHandler.Success<UserDTO?>(user, "User Retrieved SuccessFully");
                            }
    }
}
