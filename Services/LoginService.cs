namespace CurrencyConverter.Services
{
    public class LoginService : ILoginService
    {
        private const string UserName = "Admin";
        private const string Password = "123";

        public bool Check(string userName, string password)
        {
            return userName == UserName && password == Password;
        }
    }
}
