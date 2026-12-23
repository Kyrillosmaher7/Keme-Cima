
using EyeScenceApp.Domain.Entities;
using EyeScenceApp.Domain.RepositoriesInterfaces;
using EyeScenceApp.Infrastructure.DbContext;
using Microsoft.EntityFrameworkCore;

namespace EyeScenceApp.Infrastructure.Repositories
{
    public class RateReactionsRepository : GenericRepository<RatesReactions>, IRateReactionsRepository
    {

        public RateReactionsRepository(ApplicationDbContext context) : base(context)
        {

        }

        public async Task<RatesReactions?> GetByUseReactOnRateAsync(string UserId, Guid RateId)
        {
            var react = await _dbContext.RatesReactions.FirstOrDefaultAsync(r => r.UserId == UserId && r.RateId == RateId);
            return react;
        }
    }
}