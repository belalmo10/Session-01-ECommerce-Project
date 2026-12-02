using E_Commerce.Application.Common.Enum;

namespace E_Commerce.Application.Common
{
    public record Error(string Code , string Description , ErrorType ErrorType = ErrorType.Failure)
    {
        public static Error Failure(string code = "General.Failure" , string description = "General Failure Has Occurred")
        {
            return new Error(code , description , ErrorType.Failure);
        }
        public static Error Validation(string code = "General.Validation" , string description = "General Validation Error Has Occurred")
        {
            return new Error(code , description , ErrorType.Validation);
        }
        public static Error NotFound(string code = "General.NotFound" , string description = "Resource NotFound")
        {
            return new Error(code , description , ErrorType.NotFound);
        }
        public static Error Conflict(string code = "General.Conflict" , string description = "General Conflict Has Occurred")
        {
            return new Error(code , description , ErrorType.Conflict);
        }
        public static Error Unauthorize(string code = "General.UnAuthorize" , string description = "Access Is Denied Due To Bad Roles")
        {
            return new Error(code , description , ErrorType.Unauthorized);
        }
        public static Error Forbidden(string code = "General.Forbidden" , string description = "This Operation Is Forbidden")
        {
            return new Error(code , description , ErrorType.Forbidden);
        }
        public static Error InvalidCredential(string code = "General.InvalidCredential" , string description = "Provided Credentials Is Invalid")
        {
            return new Error(code , description , ErrorType.InvalidCredentials);
        }
    }
}