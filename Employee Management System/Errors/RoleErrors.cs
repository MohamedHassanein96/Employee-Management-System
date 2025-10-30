namespace Employee_Management_System.Errors
{
    public static class RoleErrors
    {
        public static readonly Error RoleNotFound = new(Code: "Role.RoleNotFound", Description: "Role NotFound", StatusCodes.Status404NotFound);

    }
}
