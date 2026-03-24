namespace RetailOrdering.Api.Services.Interfaces;

public interface IAdminCredentialService
{
    (string Email, string Password, string FirstName, string LastName) GetOrCreateDefaultAdminCredentials();
    bool ValidateAdminLogin(string email, string password);
}
