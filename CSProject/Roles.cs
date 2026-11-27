namespace CSProject
{
    /// <summary>Role ids used in the UserDetails.RoleId column.</summary>
    public static class Roles
    {
        public const string Owner = "R-001";
        public const string Manager = "R-002";
        public const string Ceo = "R-003";
        public const string HR = "R-004";
        public const string Employee = "R-005";
    }

    /// <summary>Who is logged in right now (replaces the hard-coded "Owner-01"/"Manager-01" ids).</summary>
    public static class Session
    {
        public static string UserId { get; private set; }
        public static string RoleId { get; private set; }

        public static void Start(string userId, string roleId)
        {
            UserId = userId;
            RoleId = roleId;
        }

        public static void End()
        {
            UserId = null;
            RoleId = null;
        }
    }
}
