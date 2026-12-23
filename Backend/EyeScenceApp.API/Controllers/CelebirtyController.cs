using EyeScenceApp.API.Helpers;
using EyeScenceApp.Application.Bases;

using EyeScenceApp.Application.DTOs.Awards.CelebirtyAwards;
using EyeScenceApp.Application.DTOs.Crew.Base;
using EyeScenceApp.Application.DTOs.DigitalContent;
using EyeScenceApp.Application.IServices;
using EyeScenceApp.Domain.Entities;
using EyeScenceApp.Domain.ProjectedModels;
using EyeScenceApp.Domain.Wrappers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace EyeScenceApp.API.Controllers
{
    [ApiController]
    public class CelebirtyController : ControllerBase
    {
        private readonly ICelebirtyService _CelebirtyService;
        public CelebirtyController(ICelebirtyService CelebirtyService)
        {
            _CelebirtyService = CelebirtyService;
        }

        [HttpGet(Router.Celebirty.GetById)]
        public async Task<IActionResult> GetCelebirtyByIdAsync([FromRoute]Guid Id)
        {
         
            var response = await _CelebirtyService.GetCelebirtyByIdAsync(Id);
            return Router.FinalResponse<CelebirtyBaseDTO>(response);
        }
        [HttpGet(Router.Celebirty.GetAll)]
        public async Task<IActionResult> GetAllCelebirtiesInDepartmentAsync([FromQuery]Guid DepartmentId,[FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {

            var response = await _CelebirtyService.GetCelebirtiesByDepartmentAsync(
                DepartmentId : DepartmentId,
                PageNumber: pageNumber,
                PageSize: pageSize
            );
            return Router.FinalResponse<PaginatedResult<CelebirtyBaseDTO>>(response);
        }
        [HttpGet(Router.Celebirty.SearchCelebirtysByName)]
        public async Task<IActionResult> GetCelebirtyByNameAsync([FromRoute]string name)
        {

            var response = await _CelebirtyService.SearchCelebirtAsync(name);
            return Router.FinalResponse<IEnumerable<CelebirtyBaseDTO>>(response);
        }
        // [HttpGet(Router.Celebirty.FilterCelebirtys)]
        // public async Task<IActionResult> FilterCelebirtys([FromQuery] CelebirtyFilterDTO dto)
        // {

        //     var response = await _CelebirtyService.FilterCelebirtyAsync(dto);
        //     return Router.FinalResponse<ICollection<CelebirtyBaseDTO>>(response);
        // }


        // [HttpGet(Router.Celebirty.GetCelebirtyAwards)]
        // public async Task<IActionResult> GetCelebirtyAwards([FromRoute] Guid Id)
        // {

        //     var response = await _CelebirtyService.GetCelebirtyAwardsAsync(Id);
        //     return Router.FinalResponse<ICollection<CelebirtyAwardDTO>>(response);
        // }

        [HttpGet(Router.Celebirty.GetCelebirtyWorks)]
        public async Task<IActionResult> GetCelebirtyWorks([FromRoute] Guid Id)
        {

            var response = await _CelebirtyService.GetCelebirtyWorksAsync(Id);
            return Router.FinalResponse<IEnumerable<CelebirtyWorkprojection>>(response);
        }
        // [HttpPost(Router.Celebirty.CreateCelebirty)]
        // public async Task<IActionResult> CreateCelebirtyAsync([FromForm] CreateCelebirtyBaseDTO CelebirtyBaseDTO)
        // {
        //     var response = await _CelebirtyService.CreateCelebirtyAsync(CelebirtyBaseDTO);
        //     return Router.FinalResponse<bool>(response);
        // }

        // [HttpPut(Router.Celebirty.UpdateCelebirty)]
        // public async Task<IActionResult> UpdateCelebirtyAsync([FromForm] UpdateCelebirtyBaseDTO CelebirtyBaseDTO)
        // {
        //     var response = await _CelebirtyService.UpdateCelebirtyAsync(CelebirtyBaseDTO);
        //     return Router.FinalResponse<bool>(response);
        // }

        // [HttpDelete(Router.Celebirty.DeleteCelebirty)]
        // public async Task<IActionResult> DeleteCelebirtyAsync(Guid Id)
        // {
        //     var response = await _CelebirtyService.DeleteCelebirtyAsync(Id);
        //     return Router.FinalResponse<bool>(response);
        // }
    }
}
