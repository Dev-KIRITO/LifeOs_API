namespace ToDoList.Services
{
    // Fonte única do nome do cookie de sessão (usada em Program.cs e AuthController)
    public static class AuthCookieDefaults
    {
        public const string Name = "lifeos.session";
        public const string ConfigurationKey = "Auth:CookieName";
    }
}
