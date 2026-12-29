namespace CurrencyConverter.Services
{
    public interface ILoginService
    {
        bool Check(string userName, string password);
    }
}
