using EyeScenceApp.Domain.Bases;
using EyeScenceApp.Domain.Entities;
using EyeScenceApp.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EyeScenceApp.Domain.RepositoriesInterfaces
{
    public interface IImageRepository:IGenericRepository<Image>
    {
        public Task<IEnumerable<Image>> GetImagesByOwnerId(Guid ownerId , ImageOwnerType ownerType);
        public Task<Dictionary<Guid,List<Image>>> GetImagesByOwnersIds(IReadOnlyCollection<Guid> ownersIds, ImageOwnerType ownerType);

    }
}
