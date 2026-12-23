
using EyeScenceApp.Domain.Enums;

namespace EyeScenceApp.Domain.Entities
{
    public class RatesReactions
    {
        public Guid Id { get; set; }
        public Guid RateId { get; set; }
        public string UserId { get; set; }
        public ReactionType ReactionType { get; set; } // LIKE or DISLIKE
        public DateTime CreatedAt { get; set; }


        public ApplicationUser? User { get; set; }
        public Rate? Rate { get; set; }
        public RatesReactions()
        {

        }
        public RatesReactions(string userId, Guid rateId, ReactionType reactionType)
        {
            RateId = rateId;
            UserId = userId;
            ReactionType = reactionType;
            CreatedAt = DateTime.UtcNow;

        }


        public static RatesReactions Create(string userId, Guid rateId, ReactionType reactionType)
        {
            return new RatesReactions(userId, rateId, reactionType);
        }
        // BEHAVIORES

        public void switchType(ReactionType newReactionType)
        {
            if (newReactionType == ReactionType.LIKE && this.ReactionType == ReactionType.DISLIKE)
            {
                this.ReactionType = ReactionType.LIKE;
            }
            else if (newReactionType == ReactionType.DISLIKE && this.ReactionType == ReactionType.LIKE)
            {
                this.ReactionType =ReactionType.DISLIKE;
            }
            else
            {
                throw new Exception("There is no Differ in Reaction Type!");
            }
        }


    }
}