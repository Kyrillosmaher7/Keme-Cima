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
        public async Task<Response<UserDTO?>> UpdateApplicationUserAsync(UpdateUserDTO userdto)
                            {
                                if (userdto == null)
                                    return _responseHandler.BadRequest<UserDTO?>("Dto is Null");

                                var ExistingUser = await _ApplicationUserRepository.GetByIdAsync(userdto.Id);
                                if (ExistingUser == null)
                                    return _responseHandler.Failed<UserDTO?>("user not Found");
                                _mapper.Map(userdto, ExistingUser);
                                var result = await _ApplicationUserRepository.UpdateApplicationUserAsync(ExistingUser);
                                if (!result.Succeeded)
                                {
                                    return _responseHandler.Failed<UserDTO?>("Error Happend when update ApplicationUser");
                                }
                                return _responseHandler.Success<UserDTO?>(_mapper.Map<UserDTO?>(ExistingUser), "User Login SuccessFully");
                            }
    }
}
