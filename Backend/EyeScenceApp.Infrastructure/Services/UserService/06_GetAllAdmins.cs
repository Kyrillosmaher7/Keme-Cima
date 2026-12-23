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
        public async Task<Response<IEnumerable<ApplicationAdminDTO>>> GetAllAdmins()
                            {
                                var admins = await _ApplicationUserRepository.GetAllAdminsAsync();

                                if (admins == null)
                                    return _responseHandler.Failed<IEnumerable<ApplicationAdminDTO>>("Can not retrieve Admins");
                                var usersDTOs = _mapper.Map<IEnumerable<ApplicationAdminDTO>>(admins);

                                return _responseHandler.Success<IEnumerable<ApplicationAdminDTO>>(usersDTOs);
                            }
    }
}
