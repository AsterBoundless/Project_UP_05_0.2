namespace ConferenceApi.DTOs;

public record UpdateApplicationStatusRequest(string Status);

public record AdminApplicationResponse(
    int Id,
    string UserLogin,
    string UserFullName,
    string RoomName,
    DateOnly StartDate,
    string PaymentMethod,
    string Status
);
