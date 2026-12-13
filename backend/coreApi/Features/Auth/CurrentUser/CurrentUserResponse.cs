namespace CoreApi.Features.Auth.CurrentUser;

public record CurrentUserResponse(string Email, string[] Roles);
