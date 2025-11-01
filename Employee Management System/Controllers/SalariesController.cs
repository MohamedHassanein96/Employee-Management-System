namespace Employee_Management_System.Controllers
{
    [Route("api/employees/{id}/[controller]")]
    [ApiController]
    public class SalariesController(ISalaryService _salaryService) : ControllerBase
    {
        [HttpPost("")]
        public async Task<IActionResult> Add([FromRoute] int id, [FromBody] SalaryRequest request ,CancellationToken cancellationToken)
        {
           var result = await _salaryService.AddAsync(id, request, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }
        [HttpPut("{salaryId}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromRoute] int salaryId ,[FromBody] SalaryRequest request, CancellationToken cancellationToken)
        {
            var result = await _salaryService.UpdateAsync(id,salaryId, request, cancellationToken);
            return result.IsSuccess ? NoContent() : result.ToProblem();
        }
        [HttpGet("")]
        public async Task<IActionResult> Get([FromRoute] int id, CancellationToken cancellationToken)
        {
            var result = await _salaryService.GetAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }
    }
}
