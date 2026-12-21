namespace SulyEcom.Application.Models.User;
public record UserChangePasswordRequest(string UserCurrentPassword, string UserPassword, string UserPasswordReply);
