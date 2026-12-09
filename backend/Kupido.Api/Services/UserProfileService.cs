using Kupido.Api.Dtos;
using Kupido.Api.Entities;
using Kupido.Api.Repositories;

namespace Kupido.Api.Services;

public interface IUserProfileService
{
    Task<UserProfileDto?> GetAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<UserProfileDto?> UpdateAsync(Guid userId, UpdateUserProfileRequest request, CancellationToken cancellationToken = default);
}

public sealed class UserProfileService(IUserRepository repository) : IUserProfileService
{
    public async Task<UserProfileDto?> GetAsync(Guid userId, CancellationToken cancellationToken = default) =>
        ToDto(await repository.FindByIdAsync(userId, cancellationToken));

    public async Task<UserProfileDto?> UpdateAsync(Guid userId, UpdateUserProfileRequest request, CancellationToken cancellationToken = default)
    {
        var user = await repository.FindByIdAsync(userId, cancellationToken);
        if (user is null) return null;
        user.Name = request.Name.Trim();
        user.Location = string.IsNullOrWhiteSpace(request.Location) ? null : request.Location.Trim();
        user.Phone = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim();
        await repository.SaveChangesAsync(cancellationToken);
        return ToDto(user);
    }

    private static UserProfileDto? ToDto(User? user) => user is null ? null : new(user.Id, user.Email, user.Name, user.Location, user.Phone);
}
