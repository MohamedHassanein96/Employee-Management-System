namespace Employee_Management_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController(IEmployeeService _employeeService) : ControllerBase
    {

        [HttpGet("{id}")]
        [Authorize(Roles = $"{DefaultRoles.HR},{DefaultRoles.Manager},{DefaultRoles.Member}")]
        public async Task<IActionResult> Get([FromRoute] int id, CancellationToken cancellationToken)
        {

            var result = await _employeeService.GetAsync(id, User.GetUserRole(), User.GetUserId(), cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpGet("")]
        [Authorize(Roles = $"{DefaultRoles.HR},{DefaultRoles.Manager}")]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var result = await _employeeService.GetAllAsync(cancellationToken);
            return Ok(result.Value);
        }

        [HttpPost("{id}")]
        [Authorize(Roles = DefaultRoles.HR)]
        public async Task<IActionResult> Add([FromRoute] int id, [FromBody] RegisterEmployeeRequest request, CancellationToken cancellationToken)
        {
            var result = await _employeeService.AddAsync(id, request, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }


        [HttpPut("{id}/change-email")]
        [Authorize(Roles = $"{DefaultRoles.HR},{DefaultRoles.Member}")]
        public async Task<IActionResult> UpdateEmail([FromRoute] int id, [FromBody] UpdateEmailRequest request, CancellationToken cancellationToken)
        {
            var result = await _employeeService.UpdateEmailAsync(id, request, cancellationToken);
            return result.IsSuccess ? NoContent() : result.ToProblem();
        }

        [HttpPut("{id}")]
        [Authorize(Roles = $"{DefaultRoles.HR},{DefaultRoles.Member}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateEmployeeRequest request, CancellationToken cancellationToken)
        {
            var result = await _employeeService.UpdateAsync(id, User.GetUserRole(), User.GetUserEmail(), request, cancellationToken);
            return result.IsSuccess ? NoContent() : result.ToProblem();
        }




        [HttpDelete("{id}")]
        [Authorize(Roles = DefaultRoles.HR)]
        public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken cancellationToken)
        {
            var result = await _employeeService.DeleteAsync(id, User.GetUserId(), cancellationToken);
            return result.IsSuccess ? NoContent() : result.ToProblem();
        }
    }
}
