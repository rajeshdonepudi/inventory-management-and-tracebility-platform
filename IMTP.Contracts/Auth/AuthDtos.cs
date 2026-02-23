namespace IMTP.Contracts.Auth;

public record LoginRequest(string Email, string Password);
public record RegisterRequest(string FirstName, string LastName, string Email, string Password);
public record CreateUserRequest(string FirstName, string LastName, string Email, string Password, string Role);
public record AuthResponse(string Token, string Email, string FirstName, string LastName, string Role);
public record UpdateProfileRequest(string FirstName, string LastName);
public record ChangePasswordRequest(string CurrentPassword, string NewPassword);
