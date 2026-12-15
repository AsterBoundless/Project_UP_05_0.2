namespace ConferenceApi.DTOs;

public record CreateApplicationRequest(int RoomId, DateOnly StartDate, int PaymentMethodId);

public record ApplicationResponse(
    int Id,
    string RoomName,
    DateOnly StartDate,
    string PaymentMethod,
    string Status,
    string? Review
);

public record CreateReviewRequest(string Feedback);
