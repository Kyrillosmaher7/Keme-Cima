using EyeScenceApp.Domain.Entities;
using EyeScenceApp.Domain.Enums;
using EyeScenceApp.Domain.RepositoriesInterfaces;
using EyeScenceApp.Infrastructure.DbContext;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace EyeScenceApp.Infrastructure.Repositories
{
    public class ImageRepository : GenericRepository<Image>,IImageRepository
    {
        #region Field(s)
        private readonly ApplicationDbContext _dbContext;

        #endregion

        #region Constructor(s)
        public ImageRepository(ApplicationDbContext dBContext) : base(dBContext)
        {
            _dbContext = dBContext ?? throw new ArgumentNullException(nameof(_dbContext), "ApplicationDbContext cannot be null.");

        }


        #endregion

        #region Method(s)

        // public async Task<IEnumerable<Image>> GetAllImagesByCelebirtyIdAsync(Guid Id)
        // {
        //     return await _dbContext.Image.Where(im => im.OwnerGuid == Id && im.OwnerType == Domain.Enums.ImageOwnerType.Celebirty).ToListAsync();
        // }

        // public async Task<Image?> GetPrimaryImagesAsync(Guid Id)
        // {
        //     var result = await _dbContext.Image.FirstOrDefaultAsync(im => im.OwnerGuid == Id && im.OwnerType == Domain.Enums.ImageOwnerType.Celebirty&& im.IsPrimary);
        //     return result;
        // }

        // public async Task<bool> AddCelebirtyImage(Image image)
        // {
        //      await _dbContext.Image.AddAsync(image);
        //      return await _dbContext.SaveChangesAsync() >1;
        // }
        // public async Task<Image?> GetImageById (Guid id , bool asTracking = false)
        // {
        //     return asTracking ?
        //                         await _dbContext.Image.AsTracking().FirstOrDefaultAsync(img => img.Id == id)
        //                        : await _dbContext.Image.AsNoTracking().FirstOrDefaultAsync(img => img.Id == id);

        // }

        public async Task<IEnumerable<Image>> GetImagesByOwnerId(Guid ownerId, ImageOwnerType ownerType)
        {
            var images = await _dbContext.Image.Where(im => im.OwnerGuid == ownerId && im.OwnerType == ownerType).ToListAsync();
            return images;
        }

        public async Task<Dictionary<Guid, List<Image>>> GetImagesByOwnersIds(IReadOnlyCollection<Guid> ownersIds,ImageOwnerType ownerType)
        {
            if (ownersIds == null || ownersIds.Count == 0)
                return new Dictionary<Guid, List<Image>>();

            var images = await _dbContext.Image
                .AsNoTracking()
                .Where(im =>
                    ownersIds.Contains(im.OwnerGuid) &&
                    im.OwnerType == ownerType)
                .ToListAsync();

            return images
                .GroupBy(im => im.OwnerGuid)
                .ToDictionary(
                    group => group.Key,
                    group => group.ToList()
                );
        }


        #endregion

    }
}
