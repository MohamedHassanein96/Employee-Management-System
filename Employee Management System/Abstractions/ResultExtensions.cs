using Microsoft.AspNetCore.Http.HttpResults;

namespace Employee_Management_System.Abstractions
{
    public static class ResultExtensions
    {
        public static ObjectResult ToProblem(this Result result)
        {
            if (result.IsSuccess)
            {
                throw new InvalidOperationException("cannot convert success result to a problem");
            }


            var problem = Results.Problem(statusCode: result.Error.StatusCode) as ProblemHttpResult;

            var problemDetails = new ProblemDetails
            {
                Status = result.Error.StatusCode,
                Type = problem!.ProblemDetails.Type,
                Title = problem.ProblemDetails.Title,
                Extensions = new Dictionary<string, object?>
                {
                    {
                        "errors" , new []
                        {
                            result.Error.Code,
                            result.Error.Description,
                        }
                    }
                }
            };
            return new ObjectResult(problemDetails);
        }
    }
}
