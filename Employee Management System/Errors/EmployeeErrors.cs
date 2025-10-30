namespace Employee_Management_System.Errors
{
    public class EmployeeErrors
    {
        public static readonly Error EmployeeNotFound = new(Code: "Employee.EmployeeNotFound", Description: "Employee NotFound", StatusCodes.Status404NotFound);
        public static readonly Error DuplicatedEmailEmployee= new(Code: "Employee.DuplicatedEmailEmployee", Description: "this Email is already existed", StatusCodes.Status409Conflict);
        public static readonly Error ForbiddenAccess= new(Code: "Employee.ForbiddenAccess", Description: "You are not allowed to access this employee record.", StatusCodes.Status403Forbidden);

    }
}
