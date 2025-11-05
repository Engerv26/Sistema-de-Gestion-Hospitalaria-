namespace Sistema_de_Gestión_de_Hospital_API.Services.Interfaces
{
    public interface IAuthService
    {
        Task<string?> LoginAsync(string email, string password);
    }
}
