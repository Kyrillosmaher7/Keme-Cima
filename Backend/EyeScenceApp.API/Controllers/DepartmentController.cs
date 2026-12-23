using EyeScenceApp.API.Helpers;
using EyeScenceApp.Application.IServices;
using EyeScenceApp.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace EyeScenceApp.API.Controllers
{
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentService _departmentService;
        public DepartmentController(IDepartmentService departmentService)
        {
            _departmentService = departmentService ?? throw new ArgumentNullException(nameof(departmentService), "Departement service cannot be null.");
        }
        /// <summary>
        /// Retrieves all available Departments.
        /// </summary>
        /// <remarks>
        /// Returns the complete collection of Departments registered
        /// in the Eye Scene application.
        /// </remarks>
        /// <returns>
        /// An HTTP response containing a collection of genre details.
        /// </returns>
        [HttpGet(Router.Department.GETALL)]
        [SwaggerOperation(
            Summary = "Get all departments",
            Description = "Retrieves all departments registered in the Eye Scene application.")]
        [ProducesResponseType(typeof(IEnumerable<Department>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllasync()
        {
            var response = await _departmentService.GetAllDepartmentsAsync();
            return Router.FinalResponse<IEnumerable<Department>>(response);
        }


        /// <summary>
        /// Retrieves a Department by its unique identifier.
        /// </summary>
        /// <param name="Id">
        /// The unique identifier of the Department.
        /// </param>
        /// <returns>
        /// An HTTP response containing the requested Department details.
        /// </returns>
        [HttpGet(Router.Department.GETBYID)]
        [SwaggerOperation(
            Summary = "Get Department by ID",
            Description = "Retrieves the details of a specific Department using its unique identifier.")]
        [ProducesResponseType(typeof(Department), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetById([FromRoute] Guid Id)
        {

            var response = await _departmentService.GetDepartmentByIdAsync(Id);
            return Router.FinalResponse<Department>(response);
        }

        /// <summary>
        /// Retrieves a Department's Roles by it department unique identifier.
        /// </summary>
        /// <param name="Id">
        /// The unique identifier of the Department.
        /// </param>
        /// <returns>
        /// An HTTP response containing the requested Roles details.
        /// </returns>
        [HttpGet(Router.Department.GetRoles)]
        [SwaggerOperation(
            Summary = "Get Department's Roles ",
            Description = "Retrieves the roles In specific Department using its unique identifier.")]
        [ProducesResponseType(typeof(IEnumerable<Role>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetDepartmentRolesAsync([FromRoute] Guid Id)
        {

            var response = await _departmentService.GetDepartmentRolesAsync(Id);
            return Router.FinalResponse<IEnumerable<Role>>(response);
        }



    }
}
