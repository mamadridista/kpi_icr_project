using kpi_icr_project.Enums;
using kpi_icr_project.Models;
using kpi_icr_project.Utilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace kpi_icr_project.Services
{
    public class UserService : IUserService
    {
        private readonly IConfiguration _config;
        private readonly AppDbContext _context;

        public UserService(IConfiguration config, AppDbContext context)
        {
            _config = config;
            _context = context;
        }

        // ------------------------------
        //  LOGIN
        // ------------------------------
        public async Task<(string accessToken, string refreshToken)?> LoginAsync(string username, string password)
        {
            var hashedPassword = HashPassword(password);

            var user = await _context.Users
                .SingleOrDefaultAsync(u => u.Username == username && u.Password == hashedPassword);

            if (user == null)
                return null;

            // Access Token
            var accessToken = GenerateToken(user.Id, user.Username, user.Role.ToString());

            // Refresh Token
            var refreshToken = TokenHelper.GenerateRefreshToken();
            var refreshTokenHash = TokenHelper.ComputeSha256Hash(refreshToken);

            user.RefreshToken = refreshTokenHash;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(30);

            await _context.SaveChangesAsync();

            return (accessToken, refreshToken);
        }



        // ------------------------------
        //  REGISTER
        // ------------------------------
        public async Task<bool> RegisterAsync(string username, string password, kpi_icr_project.Enums.UserRole role)
        {
            if (await _context.Users.AnyAsync(u => u.Username == username))
                return false; // user exists

            var hashedPassword = HashPassword(password);

            var user = new User
            {
                Username = username,
                Password = hashedPassword,
                Role = role
            };

            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            return true;
        }

        // ----------------------------
        //  Refresh Token
        // ----------------------------
        public async Task<(string accessToken, string refreshToken)?> RefreshTokenAsync(string refreshToken)
        {
            var refreshTokenHash = TokenHelper.ComputeSha256Hash(refreshToken);

            var user = await _context.Users.SingleOrDefaultAsync(u =>
                u.RefreshToken == refreshTokenHash &&
                u.RefreshTokenExpiryTime > DateTime.UtcNow
            );

            if (user == null)
                return null;

            try
            {
                var newAccessToken = GenerateToken(user.Id, user.Username, user.Role.ToString());
                var newRefreshToken = TokenHelper.GenerateRefreshToken();
                var newRefreshTokenHash = TokenHelper.ComputeSha256Hash(newRefreshToken);

                user.RefreshToken = newRefreshTokenHash;
                user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(30);

                await _context.SaveChangesAsync();

                return (accessToken:newAccessToken, refreshToken:newRefreshToken);
            }
            catch (Exception e)
            {

                throw;
            }
        }



        // ------------------------------
        //  GENERATE JWT
        // ------------------------------
        private string GenerateToken(int Id, string username, string role)
        {
            var jwtSettings = _config.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]));

            var claims = new List<Claim>
        {
            new Claim("Id", Id.ToString()),
            new Claim(ClaimTypes.Name, username),
            new Claim(ClaimTypes.Role, role)

        };

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(double.Parse(jwtSettings["ExpireMinutes"])),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }


        // ------------------------------
        //  HASH PASSWORD
        // ------------------------------
        private string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            var builder = new StringBuilder();

            foreach (var b in bytes)
                builder.Append(b.ToString("x2"));

            return builder.ToString();
        }
    }

}
