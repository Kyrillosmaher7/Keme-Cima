using AutoMapper;
using EyeScenceApp.Application.Bases;
using EyeScenceApp.Application.DTOs.DigitalContent;
using EyeScenceApp.Application.DTOs.Rates;
using EyeScenceApp.Application.IServices;
using EyeScenceApp.Domain.Entities;
using EyeScenceApp.Domain.Enums;
using EyeScenceApp.Domain.RepositoriesInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace EyeScenceApp.Infrastructure.Services
{
    public partial class RateService : IRateService
    {
            

            

            

            

            

            

            

            

            

            

            

            

            
                    

                    

                    

                    

                    

                    

                    

                    

                    

                    

                    

                    

                    
                    
                    
                        private readonly IRatingRepository _ratingRepository;
                        private readonly IRateReactionsRepository _rateReactionsRepository;
                        private readonly IApplicationUserRepository _userRepository;
                        private readonly IDigitalContentRepository _digitalContentRepository;
                        private readonly IMapper _mapper;
                        private readonly ResponseHandler _responseHandler;



                    


                    


            

        public RateService(IRatingRepository ratingRepository, IApplicationUserRepository userRepository, IMapper mapper, ResponseHandler responseHandler, IRateReactionsRepository rateReactionsRepository, IDigitalContentRepository digitalContentRepository)
                        {
                            _ratingRepository = ratingRepository ?? throw new ArgumentNullException(nameof(ratingRepository));
                            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
                            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
                            _responseHandler = responseHandler ?? throw new ArgumentNullException(nameof(responseHandler));
                            _rateReactionsRepository = rateReactionsRepository ?? throw new ArgumentNullException(nameof(rateReactionsRepository));
                            _digitalContentRepository = digitalContentRepository ?? throw new ArgumentNullException(nameof(digitalContentRepository));
                        }
    }
}
