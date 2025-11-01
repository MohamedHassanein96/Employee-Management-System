namespace Employee_Management_System.Errors
{
    public class SalaryErrors
    {
        public static readonly Error SalaryNotFound = new(Code: "Salary.SalaryNotFound", Description: "Salary NotFound", StatusCodes.Status404NotFound);

    }
}
