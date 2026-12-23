using EyeScenceApp.Domain.Entities;
using EyeScenceApp.Domain.ProjectedModels;
using EyeScenceApp.Domain.RepositoriesInterfaces;
using EyeScenceApp.Infrastructure.DbContext;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EyeScenceApp.Infrastructure.Repositories
{
    public class CelebirtyRepository : GenericRepository<Celebrity>, ICelebirtyRepository
    {
        #region Field(s)
        private readonly ApplicationDbContext _dbContext;
        #endregion

        #region Constructor(s)
        public CelebirtyRepository(ApplicationDbContext dBContext) : base(dBContext)
        {
            _dbContext = dBContext ?? throw new ArgumentNullException(nameof(_dbContext), "ApplicationDbContext cannot be null.");

        }





        #endregion

        #region Method(s)


        public async Task<IEnumerable<Celebrity>> GetCelebritiesByNameAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Name cannot be null or empty.", nameof(name));
            }

            return await _dbContext.Celebrities
                            .Where(c =>
                                EF.Functions.Like(c.FirstName, $"%{name}%") ||
                                EF.Functions.Like(c.LastName, $"%{name}%") ||
                                (c.MiddleName != null &&
                                    EF.Functions.Like(c.MiddleName, $"%{name}%")))
                            .ToListAsync();
        }
        public async Task<IEnumerable<Celebrity>> GetCelebritiesInDigitalContentAsync(Guid DigitalContentId)
        {
            if (DigitalContentId == Guid.Empty)
            {
                throw new ArgumentException("DigitalContentId cannot be empty.", nameof(DigitalContentId));
            }

            return await _dbContext.Celebrities
                                   .Include(c => c.WorksOn)
                                   .Where(c => c.WorksOn.Any(dc => dc.DigitalContentId == DigitalContentId))
                                   .ToListAsync();
        }
        public async Task<IEnumerable<CelebirtyWorkprojection>> GetAllWorksForCelebirtyAsync(Guid crewId)
        {
            if (crewId == Guid.Empty)
            {
                throw new ArgumentException("CrewId cannot be empty.", nameof(crewId));
            }


            var works = await _dbContext.WorksOn
                                         .Include(w => w.DigitalContent)
                                         .Include(w => w.Role)
                                         .Where(w => w.CelebrityId == crewId)
                                         .Select(w => new CelebirtyWorkprojection
                                         {
                                             Id = w.Id,
                                             CelebirtyId = w.CelebrityId,
                                             DigitalContentId = w.DigitalContentId,
                                             DigitalContentTitle = w.DigitalContent.Title,
                                             WorkRate = w.DigitalContent.Rate,
                                             Role = w.Role.Name,
                                             PosterUrl = _dbContext.Image.FirstOrDefault(im => im.OwnerGuid == w.DigitalContentId && im.IsPrimary).Url


                                         }).ToListAsync();
            return works;

        }
        public IQueryable<Celebrity> GetCelebritiesByDepartment(Guid departmentId)
        {
            if (departmentId == Guid.Empty)
            {
                throw new ArgumentException("DepartmentId cannot be empty.", nameof(departmentId));
            }

            return _dbContext.Celebrities.Include(dc => dc.WorksOn).ThenInclude(w => w.Role)
                                   .Where(c => c.WorksOn.Any(w => w.Role.DepartmentId == departmentId))
                                  ;
        }

        public async Task<IEnumerable<DigitalContentCrewProjection>> GetDigitalContentCrewAsync(Guid DigitalContentId)
        {
            if (DigitalContentId == Guid.Empty)
            {
                throw new ArgumentException("CrewId cannot be empty.", nameof(DigitalContentId));
            }


            var works = await _dbContext.WorksOn
                                         .Include(w => w.Celebrity)
                                         .Include(w => w.Role)
                                         .Where(w => w.DigitalContentId == DigitalContentId)
                                         .Select(w => new DigitalContentCrewProjection
                                         {
                                             Id = w.CelebrityId,
                                             FirstName = w.Celebrity.FirstName,
                                             MiddleName = w.Celebrity.MiddleName,
                                             LastName = w.Celebrity.LastName,
                                             role = w.Role.Name,
                                             Image = _dbContext.Image.FirstOrDefault(im => im.OwnerGuid == w.CelebrityId && im.IsPrimary).Url


                                         }).ToListAsync();
            return works;
        }

        #endregion
    }
}
