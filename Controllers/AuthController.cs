using kpi_icr_project.Dtos;
using kpi_icr_project.Enums;
using kpi_icr_project.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IUserService _userService;

    public AuthController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        /*try
        {

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _userService.RegisterAsync(dto.Username, dto.Password, dto.Role);

            if (!result)
                return BadRequest("User already exists");

            return Ok("Registered");
        } catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }*/

        try
        {
            // 1. Null or missing body (client sent empty JSON or wrong content-type)
            if (dto == null)
            {
                return BadRequest(new
                {
                    error = "Request body is missing or malformed JSON.",
                    hint = "Ensure Content-Type is application/json and body is valid JSON."
                });
            }

            // 2. Model validation based on DataAnnotations
            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    error = "Model validation failed",
                    details = ModelState
                });
            }

            // 3. Validate basic business rules (defensive, optional)
            if (string.IsNullOrWhiteSpace(dto.Username))
                return BadRequest("Username cannot be empty.");

            if (string.IsNullOrWhiteSpace(dto.Password))
                return BadRequest("Password cannot be empty.");

            if (dto.Password.Length < 6)
                return BadRequest("Password must be at least 6 characters.");

            // 4. Check if user already exists (UserService returns false)
            var result = await _userService.RegisterAsync(dto.Username, dto.Password, dto.Role);

            if (!result)
            {
                return Conflict(new
                {
                    error = "User already exists.",
                    status = 409
                });
            }

            // 5. Registration successful
            return Created("", new
            {
                message = "User registered successfully.",
                username = dto.Username
            });
        }
        // 6. Handle common HTTP-relevant exceptions
        catch (JsonException jsonEx)
        {
            return BadRequest(new
            {
                error = "Invalid JSON format.",
                message = jsonEx.Message
            });
        }
        catch (InvalidOperationException invalidOp)
        {
            // Often database errors or service misuse
            return StatusCode(StatusCodes.Status500InternalServerError, new
            {
                error = "The server encountered an internal operation issue.",
                message = invalidOp.Message
            });
        }
        catch (TimeoutException timeoutEx)
        {
            return StatusCode(StatusCodes.Status504GatewayTimeout, new
            {
                error = "The request timed out while registering the user.",
                message = timeoutEx.Message
            });
        }
        catch (DbUpdateException dbEx)
        {
            // EF database errors
            return StatusCode(StatusCodes.Status500InternalServerError, new
            {
                error = "Database error occurred during registration.",
                message = dbEx.Message
            });
        }
        catch (UnauthorizedAccessException uaEx)
        {
            return Unauthorized(new
            {
                error = "Unauthorized access attempt.",
                message = uaEx.Message
            });
        }
        // 7. Catch-all final fallback (never leak internal messages to clients in production)
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, new
            {
                error = "An unexpected error occurred.",
                message = ex.Message
            });
        }
    }


    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var token = await _userService.LoginAsync(dto.Username, dto.Password);

        if (token == null)
            return Unauthorized("Invalid credentials");

        return Ok(new {
            AccessToken = token.Value.accessToken,
            RefreshToken = token.Value.refreshToken
        });
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromBody] RefreshTokenDto dto)
    {
        try
        {
            var newTokens = await _userService.RefreshTokenAsync(dto.RefreshToken);
            if (newTokens == null)
                return Unauthorized("Invalid or expired refresh token");

            return Ok(new
            {
                AccessToken = newTokens.Value.accessToken,
                RefreshToken = newTokens.Value.refreshToken
            });
        }
        catch (Exception e)
        {

            throw;
        }
    }
}

public class RefreshTokenDto
{
    public string RefreshToken { get; set; }
}

