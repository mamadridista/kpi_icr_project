using kpi_icr_project.Models;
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
        public async Task<string?> LoginAsync(string username, string password)
        {
            var hashedPassword = HashPassword(password);

            var user = await _context.Users
                .SingleOrDefaultAsync(u => u.Username == username && u.Password == hashedPassword);

            if (user == null)
                return null; // invalid credentials

            return GenerateToken(user.Id, user.Username, user.Role);
        }


        // ------------------------------
        //  REGISTER
        // ------------------------------
        public async Task<bool> RegisterAsync(string username, string password, string role)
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
