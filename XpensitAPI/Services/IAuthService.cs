using XpensitAPI.DTOs;

namespace XpensitAPI.Services
{
    public interface IAuthService
    {
        string Register(RegisterDto dto);
        string Login(LoginDto dto);
        LoginResponseDto? LoginWithDetails(LoginDto dto);
        string ForgotPassword(string email);
        string SendOtp(string email);
        string VerifyOtp(VerifyOtpDto dto);
        string ResetPassword(ResetPasswordDto dto);
        string ChangePassword(int userId, ChangePasswordDto dto);
        XpensitAPI.Models.User? GetProfile(int userId);
        string UpdateProfile(int userId, string name, string email);

    }
}