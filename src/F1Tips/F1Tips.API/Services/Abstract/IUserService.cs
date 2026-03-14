using F1Tips.API.DataAccess.Model;
using F1Tips.Shared.Dto;

namespace F1Tips.Api.Services;

public interface IUserService
{
    /// <summary>
    /// Adds new user
    /// </summary>
    /// <param name="userDto"></param>
    /// <returns></returns>
    Task Add(UserDto userDto);

    /// <summary>
    /// Checks if a user exists
    /// </summary>
    /// <param name="userDto"></param>
    /// <returns></returns>
    Task<bool> UserExists(UserDto userDto);

    /// <summary>
    /// Gets a user by its username
    /// </summary>
    /// <param name="username"></param>
    /// <returns></returns>
    Task<User?> GetUserByUsername(string username);

    /// <summary>
    /// Checks if password matches with saved password
    /// </summary>
    /// <param name="userDto"></param>
    /// <returns></returns>
    Task<bool> ValidateCredentials(UserDto userDto);

    /// <summary>
    /// Generetas a Jwt
    /// </summary>
    /// <param name="user"></param>
    /// <returns></returns>
    /// <exception cref="ApplicationException"></exception>
    Task<string?> GenerateJwtIfCredentialsValid(UserDto userDto);
}
