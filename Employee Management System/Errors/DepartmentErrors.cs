namespace Employee_Management_System.Errors
{
    public class DepartmentErrors
    {
        public static readonly Error DepartmentNotFound = new("Department.NotFound", "No Department was found with the given id", StatusCodes.Status404NotFound);
        public static readonly Error DuplicatedDepartmentTitle = new("Department.DuplicatedTitle", "Another Department with the same title is already exists", StatusCodes.Status409Conflict);

    }
}
