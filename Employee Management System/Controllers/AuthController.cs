namespace Employee_Management_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuthService _authService) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
        {
            var result = await _authService.GetTokenAsync(request.Email, request.Password, cancellationToken);

            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }
        [HttpPost("create")]
        [Authorize(Roles = DefaultRoles.HR)]
        public async Task<IActionResult> Create([FromBody] RegisterEmployeeRequest request, CancellationToken cancellationToken)
        {
            var result = await _authService.CreateUserAsync(request);

            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }
        [HttpDelete("")]
        [Authorize(Roles = DefaultRoles.HR)]
        public async Task<IActionResult> Deactivate([FromBody] DeactivateRequest request, CancellationToken cancellationToken)
        {
            var result = await _authService.DeactivateAsync(request);

            return result.IsSuccess ? NoContent() : result.ToProblem();
        }
        [HttpGet("")]
        [Authorize(Roles = DefaultRoles.HR)]
        public async Task<IActionResult> GetAllDeactivated(CancellationToken cancellationToken)
        {
            var result = await _authService.GetAllDeactivatedAsync(cancellationToken);
            return Ok(result.Value);
        }

        [HttpPut("")]
        [Authorize(Roles = DefaultRoles.HR)]
        public async Task<IActionResult> ReactivateUser([FromBody]ReactivateUserRequest request,CancellationToken cancellationToken)
        {
            var result = await _authService.ReactivateUserAsync(request, cancellationToken);
            return result.IsSuccess ? NoContent() : NotFound();
        }
        [HttpPut("{id}/update-email")]
        [Authorize(Roles = $"{DefaultRoles.HR},{DefaultRoles.Member}")]
        public async Task<IActionResult> UpdateEmail([FromRoute] int id, [FromBody] UpdateEmailRequest request, CancellationToken cancellationToken)
        {
            var result = await _authService.UpdateEmailAsync(id, request, cancellationToken);
            return result.IsSuccess ? NoContent() : result.ToProblem();
        }
    }
}
