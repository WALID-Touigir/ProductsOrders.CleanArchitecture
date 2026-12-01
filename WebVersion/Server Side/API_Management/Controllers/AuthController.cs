using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using API_Management.Models;
using API_Management.Models.Auth;
using BusinessLayer_Management;
using Contract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;

namespace API_Management.Controllers
{

    [Authorize]
    [Route("api/Auth")]
    public class AuthController : Controller
    {
        private clsUser _BLuser;
        private readonly ILogger<AuthController> _logger;
        int accessMinutes;
        int refreshDays;

        public AuthController(clsUser user, IConfiguration config, ILogger<AuthController> logger)
        {
            _BLuser = user;
            _logger = logger;

            accessMinutes = int.Parse(config["AccessTokenDuration:DefaultConnection"]);
            refreshDays = int.Parse(config["RefreshTokenDuration:DefaultConnection"]);
        }

        [HttpPost("login")]
        [EnableRateLimiting("AuthLimiter")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [AllowAnonymous]
        public async Task<IActionResult> login([FromBody] loginRequest request)
        {
            if (string.IsNullOrEmpty(request.UserName) || string.IsNullOrEmpty(request.Password))
                return BadRequest(new { message = "Invalid Credentials" });

            var isExist = await _BLuser.GetUserByUserName(request.UserName);

            if (!isExist)
            {
                _logger.LogInformation("Accessing To unexisting account Failed");
                return Unauthorized(new { message = "Invalid Credentials" });
            }

            var isCorrectPassword = BCrypt.Net.BCrypt.Verify(request.Password, _BLuser.user.Password); // pass in DB is : w123

            if( !isCorrectPassword)
            {
                _logger.LogInformation("Accessing account of {UserId} Failed, due to incorrect password", _BLuser.user.ID);
                return BadRequest(new {message= "Invalid Credentials" }); 
            }

            
            var accessToken = GenerateAccessToken();
            var refreshToken = await GenerateRefreshToken();

            if(accessToken == "" || refreshToken=="")
            {
                _logger.LogError("Generating Refresh Token Failed, for User : {UserID}", _BLuser.user.ID);

                return StatusCode(500, new { message = "Internal server error" }); 
            }

            _logger.LogInformation("User with UserID : {UserID}, Logged in Successfuly", _BLuser.user.ID);
            return Ok(new TokenRespond { AccessToken = accessToken, RefreshToken = refreshToken, userRole = _BLuser.user.Role});
        }

        private async Task<string> GenerateRefreshToken()
        {
            var bytes = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(bytes);
            var refreshToken = Convert.ToBase64String(bytes);

            await _BLuser.RevokeToken();
            await _BLuser.SetRefreshToken(BCrypt.Net.BCrypt.HashPassword(refreshToken), DateTime.UtcNow.AddDays(refreshDays));
            
            return refreshToken;
        }
        private string GenerateAccessToken()
        {
            try
            {
                var Claims = new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, _BLuser.user.ID.ToString()),
                    new Claim(ClaimTypes.Name, _BLuser.user.UserName),
                    new Claim(ClaimTypes.Role, _BLuser.user.Role),
                };

                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Environment.GetEnvironmentVariable("JWT_SECRET_KEY")));
                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                var token = new JwtSecurityToken(
                                                issuer: "OrdersManagment",
                                                audience: "OrdersManagmentApiUsers",
                                                claims: Claims,
                                                expires: DateTime.UtcNow.AddMinutes(accessMinutes),
                                                signingCredentials: creds
                                                );
                return new JwtSecurityTokenHandler().WriteToken(token);
            }
            catch
            {
                return "";
            }

        }

        [HttpPost("RefreshToken")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [AllowAnonymous]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshRequest token)
        {
            if (token == null|| string.IsNullOrEmpty(token.RefreshToken) || string.IsNullOrEmpty(token.UserName))
                return BadRequest("Invalid Request");

            await _BLuser.GetUserByUserName(token.UserName);
            if (_BLuser.user == null)
                return Unauthorized("Invalid refresh request");

            bool refreshValid = BCrypt.Net.BCrypt.Verify(token.RefreshToken, await _BLuser.GetValidRefreshToken());

            if(!refreshValid)
            {
                _logger.LogInformation("User with UserID : {UserID}, trying to refresh token with invalid one", _BLuser.user.ID);

                return Unauthorized("Invalid refresh token"); 
            }


            if (!await _BLuser.isRefreshTokenValid())
            {
                _logger.LogInformation("User with UserID : {UserID}, trying to refresh token with revoked one", _BLuser.user.ID);
                return Unauthorized("Refresh token no longer Valid");
            }

            var newAccessToken = GenerateAccessToken();
            var newRefreshToken = await GenerateRefreshToken();


            return Ok(new TokenRespond
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken
            });
        }

        [HttpPost("logout")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [AllowAnonymous]
        public async Task<IActionResult> Logout([FromBody] LogoutRequest refreshRequest)
        {
            if (refreshRequest == null || string.IsNullOrEmpty(refreshRequest.UserName) || string.IsNullOrEmpty(refreshRequest.RefreshToken))
                return BadRequest("Invalid Data");

            await _BLuser.GetUserByUserName(refreshRequest.UserName);

            if (_BLuser.user == null)
                return Ok();
            var isValidRefreshToken = BCrypt.Net.BCrypt.Verify(refreshRequest.RefreshToken, await _BLuser.GetValidRefreshToken());

            if (!isValidRefreshToken)
            {

                _logger.LogInformation("User with UserID : {UserID}, trying to Logout with invalid refresh Token", _BLuser.user.ID);
                return Unauthorized("Invalid Token");
            }

            var isRevoked = await _BLuser.RevokeToken();

            if (isRevoked)
            {
                _logger.LogInformation("User with UserID : {UserID}, Logged out Successfully", _BLuser.user.ID);
                return Ok("Logged out successfuly"); 
            }
            else
                return Ok();


        }

    }
}
