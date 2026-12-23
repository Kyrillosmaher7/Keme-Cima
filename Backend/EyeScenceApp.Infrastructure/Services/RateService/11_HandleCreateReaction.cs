using AutoMapper;
using EyeScenceApp.Application.Bases;
using EyeScenceApp.Application.DTOs.DigitalContent;
using EyeScenceApp.Application.DTOs.Rates;
using EyeScenceApp.Application.IServices;
using EyeScenceApp.Domain.Entities;
using EyeScenceApp.Domain.Enums;
using EyeScenceApp.Domain.RepositoriesInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace EyeScenceApp.Infrastructure.Services
{
    public partial class RateService : IRateService
    {
        private RatesReactions HandleCreateReaction(Rate theRate, string userId, ReactionType type)
                            {
                                RatesReactions? reaction = null;
                                switch (type)
                                {
                                    case ReactionType.LIKE:
                                        reaction = RatesReactions.Create(userId, theRate.Id, ReactionType.LIKE);
                                        theRate.LikesCount++;
                                        break;
                                    case ReactionType.DISLIKE:
                                        reaction = RatesReactions.Create(userId, theRate.Id, ReactionType.DISLIKE);
                                        theRate.DislikesCount++;
                                        break;
                                }
                                return reaction;

                            }
    }
}
