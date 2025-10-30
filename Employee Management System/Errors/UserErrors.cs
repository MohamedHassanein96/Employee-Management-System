namespace Employee_Management_System.Errors
{
    public static class UserErrors
    {
        public static readonly Error InvalidCredentials = new(Code: "User.InvalidCredentials", Description: "Invalid email/password", StatusCodes.Status401Unauthorized);
        public static readonly Error DisabledUser = new(Code: "User.DisabledUser", Description: "Disabled User please contact your administrator", StatusCodes.Status401Unauthorized);
        public static readonly Error UserNotFound = new(Code: "User.UserNotFound", Description: "User NotFound", StatusCodes.Status404NotFound);
        public static readonly Error DuplicatedEmail = new(Code: "User.DuplicatedEmail", Description: "this email is already existed ", StatusCodes.Status409Conflict);
    }
}
