
using EyeScenceApp.Application.Bases;
using EyeScenceApp.Application.DTOs.Crew.Base;
using EyeScenceApp.Application.DTOs.SingleDocumentries;
using EyeScenceApp.Domain.Enums;
using EyeScenceApp.Domain.Wrappers;

namespace EyeScenceApp.Application.IServices
{
    public interface ISingleDocumantryService
    {
        public Task<Response<DocumantaryDTO>> GetSingleDocumantryAsync(Guid documantryId);
        public Task<Response<IEnumerable<DocumantaryDTO>>> SearchDocumantriesByTiltle(string title);
        public Task<Response<PaginatedResult<DocumantaryDTO>>> GetAllDocumantriesAsync(int pageNumber = 1, int pageSize = 20);
        public Task<Response<IEnumerable<DocumantaryDTO>>> GetAllDocumantriesByCountryAsync(Nationality countryName);
        public Task<Response<IEnumerable<DocumantaryDTO>>> GetAllDocumantriesByRealseyearAsync(int year);
        public Task<Response<IEnumerable<DocumantaryDTO>>> getTopRatedDocumantries();
        public Task<Response<IEnumerable<DocumantaryDTO>>> GetNewRealseDocumantries();
        public Task<Response<IEnumerable<CelebirtyBaseDTO>>> GetSingleDocumantryCastAsync(Guid DocumantryId);
        public Task<Response<DocumantaryDTO>> CreateSingleDocumantryAsync(CreateDocumantryDTO createDocumantaryDTO);
        public Task<Response<DocumantaryDTO>> UpdateSingleDocumantryAsync(UpdateDocumantryDTO updateDocumantaryDTO);
        public Task<Response<bool>> DeleteSingleDocumantryAsync(Guid documantryId);
    }
}
