using Microsoft.Extensions.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using XpensitAPI.DTOs;
using XpensitAPI.Models;
using XpensitAPI.Repositories;
using XpensitAPI.Data;


namespace XpensitAPI.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepo;
        private readonly IConfiguration _config;
        private readonly AppDbContext _context;
        private readonly EmailService _emailService;
        public AuthService(IUserRepository userRepo, IConfiguration config, AppDbContext context, EmailService emailService)
        {
            _userRepo = userRepo;
            _config = config;
            _context = context;
            _emailService = emailService;
        }

        public string Register(RegisterDto dto)
        {
            var existingUser = _userRepo.GetByEmail(dto.Email);
            if (existingUser != null)
                return "Email already registered";

            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                PasswordHash = hashedPassword
            };

            _userRepo.Add(user);
            _userRepo.Save();

            return "User registered successfully";
        }

        public string Login(LoginDto dto)
        {
            var res = LoginWithDetails(dto);
            return res?.Token ?? "Invalid email or password";
        }

        public LoginResponseDto? LoginWithDetails(LoginDto dto)
        {
            var user = _userRepo.GetByEmail(dto.Email);

            if (user == null)
                return null;

            bool isValid = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);

            if (!isValid)
                return null;

            // 🔑 Generate JWT
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Role, user.Role ?? "User")
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["Jwt:Key"])
            );

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(2),
                signingCredentials: creds
            );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            return new LoginResponseDto
            {
                Token = tokenString,
                Name = user.Name
            };
        }
        public string ForgotPassword(string email)
        {
            var user = _userRepo.GetByEmail(email);

            if (user == null)
                return "User not found";

            return "Proceed to reset password";
        }
        public string SendOtp(string email)
        {
            var user = _userRepo.GetByEmail(email);

            if (user == null)
                return "User not found";

            var otp = new Random().Next(100000, 999999).ToString();

            _context.Otps.Add(new OtpEntry
            {
                Email = email,
                Code = otp,
                Expiry = DateTime.Now.AddMinutes(5)
            });

            _context.SaveChanges();

            // 🔥 SEND EMAIL HERE (THIS IS THE FIX)
            _emailService.SendEmail(
                email,
                "XPENSIT Password Reset OTP",
                $"<h2>Your OTP is: {otp}</h2><p>This OTP is valid for 5 minutes.</p>"
            );

            return "OTP sent to email";
        }

        // 🔥 VERIFY OTP
        public string VerifyOtp(VerifyOtpDto dto)
        {
            var otp = _context.Otps
                .FirstOrDefault(o => o.Email == dto.Email && o.Code == dto.Code);

            if (otp == null || otp.Expiry < DateTime.Now)
                return "Invalid or expired OTP";

            return "OTP verified";
        }
        // 🔥 RESET PASSWORD
        public string ResetPassword(ResetPasswordDto dto)
        {
            var user = _userRepo.GetByEmail(dto.Email);

            if (user == null)
                return "User not found";

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);

            _userRepo.Save();

            return "Password reset successful";
        }
        public string ChangePassword(int userId, ChangePasswordDto dto)
        {
            var user = _context.Users.FirstOrDefault(u => u.Id == userId);

            if (user == null)
                return "User not found";

            // 🔐 verify old password
            if (!BCrypt.Net.BCrypt.Verify(dto.OldPassword, user.PasswordHash))
                return "Incorrect old password";

            // 🔐 update password
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);

            _context.SaveChanges();

            return "Password changed successfully";
        }

        public User? GetProfile(int userId)
        {
            return _context.Users.FirstOrDefault(u => u.Id == userId);
        }

        public string UpdateProfile(int userId, string name, string email)
        {
            var user = _context.Users.FirstOrDefault(u => u.Id == userId);
            if (user == null) return "User not found";

            if (user.Email != email)
            {
                if (_context.Users.Any(u => u.Email == email))
                    return "Email already taken";
            }

            user.Name = name;
            user.Email = email;

            _context.SaveChanges();
            return "Profile updated successfully";
        }
    }
}