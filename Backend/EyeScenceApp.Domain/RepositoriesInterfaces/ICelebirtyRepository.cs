using EyeScenceApp.Domain.Bases;
using EyeScenceApp.Domain.Entities;
using EyeScenceApp.Domain.ProjectedModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EyeScenceApp.Domain.RepositoriesInterfaces
{
    public interface ICelebirtyRepository : IGenericRepository<Celebrity>
    {
        Task<IEnumerable<Celebrity>> GetCelebritiesByNameAsync(string name);
        IQueryable<Celebrity> GetCelebritiesByDepartment(Guid departmentId);
        Task<IEnumerable<Celebrity>> GetCelebritiesInDigitalContentAsync(Guid DigitalContentId);
        Task<IEnumerable<CelebirtyWorkprojection>> GetAllWorksForCelebirtyAsync(Guid crewId);
        Task<IEnumerable<DigitalContentCrewProjection>> GetDigitalContentCrewAsync(Guid DigitalContentId);

    }
}
