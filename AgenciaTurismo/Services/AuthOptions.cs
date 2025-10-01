namespace AgenciaTurismo.Services
{
    public interface IUserAuth
    {
        bool Validate(string username, string password);
    }

    public sealed class AuthOptions : IUserAuth
    {
        private const string USERNAME = "admin";
        private const string PASSWORD = "P@ssw0rd!";

        public bool Validate(string username, string password)
            => username == USERNAME && password == PASSWORD;
    }
}