using AutoMapper;
using EyeScenceApp.Application.Bases;
using EyeScenceApp.Application.DTOs.DigitalContent;
using EyeScenceApp.Application.DTOs.Favorites;
using EyeScenceApp.Application.DTOs.WatchList;
using EyeScenceApp.Application.IServices;
using EyeScenceApp.Domain.Entities;
using EyeScenceApp.Domain.RepositoriesInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EyeScenceApp.Infrastructure.Services
{
    public partial class WatchListService : IWatchListService
    {
            

            

            

            

            

            
                    

                    

                    

                    

                    

                    
                    
                    
                        private readonly IWatchListRepository _watchListRepository;
                        private readonly IApplicationUserRepository _userRepository;
                        private readonly IMapper _mapper;
                        private readonly ResponseHandler _responseHandler;






                    


                    


            

        public WatchListService(IWatchListRepository watchListRepository, IApplicationUserRepository userRepository, IMapper mapper, ResponseHandler responseHandler)
                        {
                            _watchListRepository = watchListRepository;
                            _userRepository = userRepository;
                            _mapper = mapper;
                            _responseHandler = responseHandler;
                        }
    }
}
