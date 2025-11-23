namespace kpi_icr_project.Services
{
    public interface IUserService
    {
        Task<string?> LoginAsync(string username, string password);
        Task<bool> RegisterAsync(string username, string password, string role);
    }

}
