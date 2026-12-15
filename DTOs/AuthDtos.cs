namespace ConferenceApi.DTOs;

public record RegisterRequest(
    string Login,
    string Password,
    string FullName,
    string Phone,
    string Email
);

public record LoginRequest(string Login, string Password);

public record AuthResponse(string Token, int UserId, string Login,
    string FullName, string Role);
