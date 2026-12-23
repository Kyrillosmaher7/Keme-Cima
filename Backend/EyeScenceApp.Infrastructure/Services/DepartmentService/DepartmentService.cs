using System.Data.Common;
using AutoMapper;
using EyeScenceApp.Application.Bases;
using EyeScenceApp.Application.IServices;
using EyeScenceApp.Domain.Entities;
using EyeScenceApp.Domain.RepositoriesInterfaces;

namespace EyeScenceApp.Infrastructure.Services
{
    public partial class DepartmentService : IDepartmentService
    {
            

            

            
                    

                    

                    
                    
                    

                        private readonly IDepartmentRepository _departmentRepository;
                        public readonly IRoleRepository _roleRepository;
                        private readonly IMapper _mapper;
                        private readonly ResponseHandler _responseHandler;




                    


                    


            

        public DepartmentService(IDepartmentRepository departmentRepository, IRoleRepository roleRepository, IMapper mapper, ResponseHandler responseHandler)
                        {
                            _departmentRepository = departmentRepository;
                            _roleRepository = roleRepository;
                            _mapper = mapper;
                            _responseHandler = responseHandler;
                        }
    }
}
