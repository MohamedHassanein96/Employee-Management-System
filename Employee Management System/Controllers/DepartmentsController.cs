namespace Employee_Management_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = DefaultRoles.HR)]

    public class DepartmentsController(IDepartmentService _departmentService) : ControllerBase
    {
        [HttpGet("{id}")]
        public async Task<IActionResult> Get([FromRoute]int id,CancellationToken cancellationToken)
        {
            var result = await _departmentService.GetAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }
        [HttpGet("")]
        [Authorize]
        public async Task<IActionResult> GetAll( CancellationToken cancellationToken)
        {
           return Ok(await _departmentService.GetAllAsync(cancellationToken));
        }

        [HttpPost("")]
        [Authorize(Roles = DefaultRoles.HR)]
        public async Task<IActionResult> Add([FromBody] DepartmentRequest request, CancellationToken cancellationToken)
        {
            var result = await _departmentService.AddAsync(request, cancellationToken);
            return result.IsSuccess ? CreatedAtAction(nameof(Get), new { result.Value.Id }, result.Value) : result.ToProblem();
           
        }

        [HttpPut("{id}")]
        [Authorize(Roles = DefaultRoles.HR)]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] DepartmentRequest request, CancellationToken cancellationToken)
        {
            var result = await _departmentService.UpdateAsync(id, request, cancellationToken);
            return result.IsSuccess ? NoContent() : result.ToProblem();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = DefaultRoles.HR)]
        public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken cancellationToken)
        {
            var result = await _departmentService.DeleteAsync(id, User.GetUserId()!, cancellationToken);
            return result.IsSuccess ? NoContent() : result.ToProblem();
        }

    }
}
