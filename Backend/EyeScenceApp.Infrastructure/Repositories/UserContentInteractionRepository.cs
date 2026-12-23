using EyeScenceApp.Domain.Entities;
using EyeScenceApp.Domain.Enums;
using EyeScenceApp.Domain.RepositoriesInterfaces;
using EyeScenceApp.Infrastructure.DbContext;
using Microsoft.EntityFrameworkCore;

namespace EyeScenceApp.Infrastructure.Repositories
{
    public class UserContentInteractionRepository : IUserContentInteractionRepository
    {
        private readonly ApplicationDbContext _context;

        public UserContentInteractionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> RecordClickAsync(string userId, Guid digitalContentId, CancellationToken cancellationToken = default)
        {
            if (!await _context.DigitalContents.AnyAsync(x => x.Id == digitalContentId, cancellationToken))
                return false;

            var click = await _context.UserContentInteractions.FirstOrDefaultAsync(
                x => x.UserId == userId
                     && x.DigitalContentId == digitalContentId
                     && x.InteractionType == InteractionType.Click,
                cancellationToken);

            if (click is null)
            {
                click = new UserContentInteraction
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    DigitalContentId = digitalContentId,
                    InteractionType = InteractionType.Click
                };
                _context.UserContentInteractions.Add(click);
            }

            click.InteractionCount++;
            // Logarithmic, so repeated clicking cannot outweigh a favorite.
            click.Strength = Math.Min(2.0, Math.Log2(1 + click.InteractionCount));
            click.OccurredAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
