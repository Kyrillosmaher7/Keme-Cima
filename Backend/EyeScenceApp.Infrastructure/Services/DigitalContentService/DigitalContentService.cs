using AutoMapper;
using EyeScenceApp.Application.Bases;
using EyeScenceApp.Application.DTOs.DigitalContent;
using EyeScenceApp.Application.DTOs.Images;
using EyeScenceApp.Application.Features.SimilaritySearch.Interfaces;
using EyeScenceApp.Application.IServices;
using EyeScenceApp.Domain.Entities;
using EyeScenceApp.Domain.Enums;
using EyeScenceApp.Domain.FiltrationTools;
using EyeScenceApp.Domain.RepositoriesInterfaces;
using EyeScenceApp.Domain.Wrappers;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EyeScenceApp.Infrastructure.Services
{
    public partial class DigitalContentService : IDigitalContentService
    {
        private readonly IGenreRepository _genreRepository;
        private readonly ICelebirtyRepository _celebirtyRepository;
        private readonly IDigitalContentRepository _digitalContentRepository;
        private readonly IAwardRepository _awardRepository;
        private readonly IImageRepository _imagesRepository;
        private readonly ICacheService _cacheService;
        private readonly IRecommendationService _recommendationService;
        private readonly IDigitalContentSimilaritySearchService _digitalContentSimilaritySearchService;
        private readonly IMapper _mapper;
        private readonly ResponseHandler _responseHandler;

        public DigitalContentService(IGenreRepository genreRepository, ICelebirtyRepository celebirtyRepository, IMapper mapper, IDigitalContentRepository digitalContentRepository, ResponseHandler responseHandler, IAwardRepository awardRepository, IImageRepository imagesRepository, IDigitalContentSimilaritySearchService digitalContentSimilaritySearchService, ICacheService cacheService, IRecommendationService recommendationService)
        {
            _genreRepository = genreRepository;
            _celebirtyRepository = celebirtyRepository;
            _mapper = mapper;
            _digitalContentRepository = digitalContentRepository;
            _responseHandler = responseHandler;
            _awardRepository = awardRepository;
            _imagesRepository = imagesRepository;
            _digitalContentSimilaritySearchService = digitalContentSimilaritySearchService;
            _cacheService = cacheService;
            _recommendationService = recommendationService;
        }
    }
}
