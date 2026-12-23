using AutoMapper;
using EyeScenceApp.Application.Bases;
using EyeScenceApp.Application.DTOs.DigitalContent;
using EyeScenceApp.Application.DTOs.Favorites;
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
    public partial class FavoritesService : IFavoritesService
    {
            

            

            

            

            

            
                    

                    

                    

                    

                    

                    
                 





                    
                    
                        private readonly IFavoriteRepository _favoritesRepository;
                        private readonly IApplicationUserRepository _userRepository;
                        private readonly ResponseHandler _responseHandler;
                        private readonly IMapper _mapper;





                    


                    


            

        public FavoritesService(IFavoriteRepository favoritesRepository, IApplicationUserRepository userRepository, IMapper mapper, ResponseHandler responseHandler)
                        {
                            _favoritesRepository = favoritesRepository;
                            _userRepository = userRepository;
                            _mapper = mapper;
                            _responseHandler = responseHandler;
                        }
    }
}
