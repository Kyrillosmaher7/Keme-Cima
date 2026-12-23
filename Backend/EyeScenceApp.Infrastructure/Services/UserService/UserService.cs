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
            

            

            

            

            

            

            

            
                    

                    

                    

                    

                    

                    

                    

                    
                    
                    
                        private readonly IApplicationUserRepository _ApplicationUserRepository;
                        private readonly IAuthenticationService _authenticationService;
                        private readonly IHttpContextAccessor _httpContextAccessor;
                        private readonly IUrlHelper _urlHelper;
                        private readonly IMapper _mapper;
                        private readonly IEmailService _emailService;
                        private readonly ResponseHandler _responseHandler;








                    


                    


            

        public UserService(
                            IApplicationUserRepository ApplicationUserRepository,
                            IAuthenticationService authenticationService,
                            IEmailService emailService,
                            IHttpContextAccessor httpContextAccessor,
                            IUrlHelper urlHelper,
                            IMapper mapper,
                            ResponseHandler responseHandler)
                        {
                            _ApplicationUserRepository = ApplicationUserRepository;
                            _authenticationService = authenticationService;
                            _emailService = emailService;
                            _httpContextAccessor = httpContextAccessor;
                            _urlHelper = urlHelper;
                            _mapper = mapper;
                            _responseHandler = responseHandler;
                        }
    }
}
