namespace Contracts.Enums
{
    public class Role
    {
        public const string RoleAdmin = "ADMIN";
        public const string RoleUser = "USER";

        public static readonly string[] AllRoles =
        [
            RoleAdmin,
            RoleUser
        ];
    }
}
