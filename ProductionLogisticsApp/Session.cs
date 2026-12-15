namespace ProductionLogisticsApp
{
    public static class Session
    {
        public static int UserID { get; set; }
        public static string FullName { get; set; }
        public static string Role { get; set; }

        public static bool HasRole(params string[] roles)
            => Role != null && System.Array.IndexOf(roles, Role) >= 0;
    }
}