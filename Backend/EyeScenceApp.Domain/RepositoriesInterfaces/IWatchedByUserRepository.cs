using EyeScenceApp.Domain.Bases;
using EyeScenceApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EyeScenceApp.Domain.RepositoriesInterfaces
{
    public interface IWatchedyUserRepository : IGenericRepository<WatchedByUser>
    {
        Task<IEnumerable<WatchedByUser>> GetWatchedByUserIdAsync(string userId);
        Task<bool> IsInWatchedListAsync(string userId , Guid digitialContentId);

    }
}
