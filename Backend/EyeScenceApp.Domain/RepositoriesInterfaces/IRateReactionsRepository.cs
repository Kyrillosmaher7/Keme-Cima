
using EyeScenceApp.Domain.Bases;
using EyeScenceApp.Domain.Entities;

namespace EyeScenceApp.Domain.RepositoriesInterfaces
{
    public interface IRateReactionsRepository : IGenericRepository<RatesReactions>
    {
        Task<RatesReactions?> GetByUseReactOnRateAsync(string UserId, Guid RateId);
    }

}