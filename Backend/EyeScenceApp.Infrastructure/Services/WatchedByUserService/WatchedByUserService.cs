using AutoMapper;
using EyeScenceApp.Application.Bases;
using EyeScenceApp.Application.DTOs.DigitalContent;
using EyeScenceApp.Application.DTOs.WatcheByuser;
using EyeScenceApp.Application.IServices;
using EyeScenceApp.Domain.Entities;
using EyeScenceApp.Domain.RepositoriesInterfaces;

namespace EyeScenceApp.Infrastructure.Services
{
    public partial class WatchedByUserService : IWatchedByUserService
    {
            

            

            

            
                    

                    

                    

                    
                    
                    
                        private readonly IWatchedyUserRepository _watchedyUserRepository;
                        private readonly IApplicationUserRepository _userRepository;
                        private readonly IMapper _mapper;
                        private readonly ResponseHandler _responseHandler;








                    


                    


            

        public WatchedByUserService(IWatchedyUserRepository watchedyUserRepository, IApplicationUserRepository userRepository, IMapper mapper, ResponseHandler responseHandler)
                        {
                            _watchedyUserRepository = watchedyUserRepository;
                            _userRepository = userRepository;
                            _mapper = mapper;
                            _responseHandler = responseHandler;
                        }
    }
}
