namespace kpi_icr_project.Services
{
    public interface IUserService
    {
        Task<(string accessToken, string refreshToken)?> LoginAsync(string username, string password);
        Task<bool> RegisterAsync(string username, string password, kpi_icr_project.Enums.UserRole role);
        Task<(string accessToken, string refreshToken)?> RefreshTokenAsync(string refreshToken);
    }

}
