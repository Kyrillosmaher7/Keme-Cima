using EyeScenceApp.Domain.Entities;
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
    public class WatchedByUserRepository : GenericRepository<WatchedByUser>,IWatchedyUserRepository
    {
        #region Field(s)
        private readonly ApplicationDbContext _context;
        #endregion
        #region Constructor(s)
        public WatchedByUserRepository(ApplicationDbContext context) : base(context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context), "ApplicationDbContext cannot be null.");
        }
        #endregion
        #region Method(s)
        public async Task<IEnumerable<WatchedByUser>> GetWatchedByUserIdAsync(string userId)
        {
            return await _context.WatchedByUser
                                            .Include(w=>w.DigitalContent)
                                            .Include(w=>w.DigitalContent).ThenInclude(d=>d.Genres).ThenInclude(g=>g.Genre)
                                            .Where(w => w.UserId == userId).ToListAsync();
        }

        public async Task<bool> IsInWatchedListAsync(string userId, Guid digitialContentId)
        {
            return await _dbContext.WatchedByUser.AnyAsync(w=>w.DigitalContentId == digitialContentId && w.UserId == userId);
        }


        #endregion
    }
}
