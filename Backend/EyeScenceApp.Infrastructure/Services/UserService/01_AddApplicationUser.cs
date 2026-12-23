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
        public async Task<Response<UserDTO?>> AddApplicationUser(CreateApplicationUserDTO dto)
                            {
                                try
                                {
                                    if (dto is null)
                                        return _responseHandler.BadRequest<UserDTO?>("Dto is Null");
                                    await _ApplicationUserRepository.BeginTransactionAsync();
                                    //Check If Email is Exists
                                    var existApplicationUser = await _ApplicationUserRepository.GetByEmailAsync(dto.Email);
                                    if (existApplicationUser != null) return _responseHandler.Failed<UserDTO?>("Email Already Exists");

                                    //Check If ApplicationUsername Exists
                                    var ApplicationUserByApplicationUserName = await _ApplicationUserRepository.GetByApplicationUsernameAsync(dto.UserName);
                                    if (ApplicationUserByApplicationUserName != null) return _responseHandler.Failed<UserDTO?>("Application UserName Already Exists ");

                                    //Create ApplicationUser
                                    var user = _mapper.Map<ApplicationUser>(dto);
                                    var result = await _ApplicationUserRepository.CreateApplicationUserAsync(user, dto.Password);
                                    //Failed to Create ApplicationUser
                                    if (!result.Succeeded)
                                        return _responseHandler.Failed<UserDTO?>(string.Join(",", result.Errors.Select(x => x.Description).ToList()));

                                    await _ApplicationUserRepository.AddToRoleAsync(user, "USER");

                                    //Send Confirm Email
                                    var code = await _ApplicationUserRepository.GenerateEmailConfirmationTokenAsync(user);
                                    var resquestAccessor = _httpContextAccessor.HttpContext.Request;
                                    var returnUrl = resquestAccessor.Scheme + "://" + resquestAccessor.Host + _urlHelper.Action("ConfirmEmail", "Authentication", new { email = user.Email, code = code });
                                    await _emailService.SendConfirmationEmailAsync(user.Email, returnUrl);

                                    await _ApplicationUserRepository.CommitTransactionAsync();

                                    return _responseHandler.Success<UserDTO?>(_mapper.Map<UserDTO?>(user), "Success");

                                }
                                catch (Exception ex)
                                {
                                    _ApplicationUserRepository.RollbackTransactionAsync();
                                    return _responseHandler.Failed<UserDTO?>("Failed To Add User");
                                }
                            }
    }
}
