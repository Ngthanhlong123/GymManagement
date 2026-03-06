using Microsoft.AspNetCore.Mvc;
using Google.Apis.Auth;
using GymManagement.DTOs;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using GymManagement.Data;
using GymManagement.Models;
using Microsoft.EntityFrameworkCore;


namespace GymManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly AppDbContext _context;

        public AuthController(IConfiguration configuration, AppDbContext context)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user = await _context.NguoiDungs
                .FirstOrDefaultAsync(x =>
                    x.TenDangNhap == dto.TenDangNhap &&
                    x.MatKhau == dto.MatKhau &&
                    x.TrangThai == "HOAT_DONG");

            if (user == null)
                return Unauthorized("Sai tài khoản hoặc mật khẩu");

            // 🔥 TẠO JWT
            var token = GenerateJwt(user);

            return Ok(new
            {
                token,
                user.IdNguoiDung,
                user.TenDangNhap,
                user.VaiTro
            });
        }


        [HttpPost("google-login")]
        public async Task<IActionResult> GoogleLogin([FromBody] GoogleLoginRequest request)
        {
            try
            {
                // 🔥 1. Verify Google token với Audience
                var settings = new GoogleJsonWebSignature.ValidationSettings
                {
                    Audience = new List<string>
                    {
                        "558975457737-7l1rkel3ckcqj5n74jc5k9dpla29gk15.apps.googleusercontent.com"
                    }
                };

                var payload = await GoogleJsonWebSignature
                    .ValidateAsync(request.IdToken, settings);

                var googleId = payload.Subject;
                var email = payload.Email;

                // 🔥 2. Tìm user theo GoogleId
                var user = await _context.NguoiDungs
                    .FirstOrDefaultAsync(x => x.GoogleId == googleId);

                if (user == null)
                {
                    user = new NguoiDung
                    {
                        TenDangNhap = email,
                        MatKhau = "GOOGLE_LOGIN",
                        GoogleId = googleId,
                        VaiTro = "HOI_VIEN",
                        NhaCungCap = "GOOGLE",
                        TrangThai = "HOAT_DONG",
                        NgayTao = DateTime.Now
                    };

                    _context.NguoiDungs.Add(user);
                    await _context.SaveChangesAsync();

                    var hv = new HoiVien
                    {
                        Email = user.TenDangNhap,
                        IdNguoiDung = user.IdNguoiDung,
                    };

                    _context.HoiViens.Add(hv);
                    await _context.SaveChangesAsync();
                }

                // 🔥 3. Tạo JWT hệ thống
                var token = GenerateJwt(user);

                return Ok(new { token });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        private string GenerateJwt(NguoiDung user)
        {
            // 1️⃣ Claims
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.TenDangNhap),
                new Claim(ClaimTypes.Role, user.VaiTro),
                new Claim("UserId", user.IdNguoiDung.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            // 2️⃣ Lấy config an toàn
            var secretKey = _configuration.GetValue<string>("Jwt:Key")
                ?? throw new Exception("JWT Key is missing in configuration");

            var issuer = _configuration.GetValue<string>("Jwt:Issuer");
            var audience = _configuration.GetValue<string>("Jwt:Audience");
            var duration = _configuration.GetValue<int>("Jwt:DurationInMinutes");

            // 3️⃣ Tạo key & credentials
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // 4️⃣ Tạo token
            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: DateTime.UtcNow.AddMinutes(duration),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
