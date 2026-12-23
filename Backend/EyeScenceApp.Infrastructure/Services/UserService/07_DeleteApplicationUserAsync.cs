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
        public async Task<Response<bool>> DeleteApplicationUserAsync(string id)
                            {
                                if (string.IsNullOrWhiteSpace(id))
                                    return _responseHandler.BadRequest<bool>(false, "Id is Null");

                                var ApplicationUser = await _ApplicationUserRepository.GetByIdAsync(id, true);
                                if (ApplicationUser == null)
                                    return _responseHandler.Failed<bool>("user not Found");

                                await _ApplicationUserRepository.DeleteApplicationUserAsync(ApplicationUser);
                                return _responseHandler.Deleted<bool>(true);
                            }
    }
}
