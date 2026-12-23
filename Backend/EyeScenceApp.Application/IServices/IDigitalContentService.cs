
using EyeScenceApp.Application.Bases;
using EyeScenceApp.Application.DTOs.DigitalContent;
using EyeScenceApp.Domain.FiltrationTools;
using EyeScenceApp.Domain.Wrappers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EyeScenceApp.Application.IServices
{
    public interface IDigitalContentService
    {
        public Task<Response<PaginatedResult<DigitalContentDTO>>> GetAllDigitalContentAsync(int pageNumber = 1, int pageSize = 20);
        public Task<Response<DigitalContentDTO>> GetByIdAsync(Guid Id);
        public Task<Response<PaginatedResult<DigitalContentDTO>>> SearchDigitalContentAsync(string searchTerm, int pageNumber = 1, int pageSize = 20);
        public Task<Response<PaginatedResult<DigitalContentDTO>>> GetDigitalContentsInGenre(int GenreId, int pageNumber = 1, int pageSize = 20);
        public Task<Response<PaginatedResult<DigitalContentDTO>>> GetTopRatedDigitalContentAsync(int pageNumber = 1, int pageSize = 20);
        public Task<Response<PaginatedResult<DigitalContentDTO>>> GetTrendingDigitalContentAsync(int pageNumber = 1, int pageSize = 20);
        public Task<Response<PaginatedResult<DigitalContentDTO>>> GetNewRealseDigitalContentAsync(int pageNumber = 1, int pageSize = 20);
        public Task<Response<PaginatedResult<DigitalContentDTO>>> GetForUserDigitalContentAsync(string userId, int pageNumber = 1, int pageSize = 20);
        public Task<Response<PaginatedResult<DigitalContentDTO>>> FilterDigitalContentsAsync(DigitalContentFilterDTO filter, int pageNumber = 1, int pageSize = 20);
        public Task<Response<PaginatedResult<DigitalContentDTO>>> GetTopRatedDigitalContentInGenreAsync(int genreId, int pageNumber = 1, int pageSize = 20);
        public Task<Response<IEnumerable<DigitalContentDTO>>> GetSimilarContentsAsync(Guid DigitalContentId, int limit = 20);
        public Task<Response<IEnumerable<DigitalContentDTO>>> SemanticSearchInContentsAsync(string query, int limit = 20);
        public Task<Response<bool>> AddGenreToDigitalContentAsync(AddGenreToDigitalContentRequest request);
        public Task<Response<bool>> AddActorToDigitalContentCastAsync(AddActorToDigitalContentCastRequest request);
        public Task<Response<bool>> AddCrewMemberToDigitalContentAsync(AddCrewMemberFromDigitalContentCastRequest request);
        public Task<Response<bool>> AddAwardToDigitalContentAsync(AddAwardToDigitalContentRequest request);
        public Task<Response<bool>> DeleteGenreFromDigitalContentAsync(DeleteGenreFromDigitalContentRequest request);
        public Task<Response<bool>> DeleteActorFromDigitalContentCastAsync(DeleteActorFromDigitalContentCastRequest request);
        public Task<Response<bool>> DeleteCrewMemberFromDigitalContentAsync(DeleteCrewMemberFromDigitalContentCastRequest request);
        public Task<Response<bool>> DeleteAwardFromDigitalContentAsync(DeleteAwardFromDigitalContentRequest request);


    }
}
