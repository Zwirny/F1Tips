using F1Tips.API.DataAccess;
using F1Tips.API.DataAccess.Model;
using F1Tips.Shared.Dto;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace F1Tips.Api.Services;

public class UserService : IUserService
{
    private readonly Db _db;

    private readonly IConfiguration _configuration;

    public UserService(Db db, IConfiguration configuration)
    {
        _db = db;
        _configuration = configuration;
    }

    public async Task Add(UserDto userDto)
    {
        if (await UserExists(userDto))
        {
            return;
        }
        string salt = Convert.ToBase64String(RandomNumberGenerator.GetBytes(128));
        string hash = BuildHash(userDto.Password, salt);

        User user = new User
        {
            Username = userDto.Username,
            Hash = hash,
            Salt = salt
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();
    }

    public async Task<bool> UserExists(UserDto userDto)
    {
        User? user = await GetUserByUsername(userDto.Username);
        if (user != null)
        {
            return true;
        }
        return false;
    }

    public async Task<User?> GetUserByUsername(string username)
    {
        return await _db.Users.FirstOrDefaultAsync(u => u.Username == username);
    }

    private static string BuildHash(string password, string salt)
    {
        return Convert.ToBase64String(KeyDerivation.Pbkdf2(
            password: password,
            salt: Convert.FromBase64String(salt),
            prf: KeyDerivationPrf.HMACSHA256,
            iterationCount: 100000,
            numBytesRequested: 256 / 8));
    }

    public async Task<bool> ValidateCredentials(UserDto userDto)
    {
        //Loads user from database
        User loginUser = await GetUserByUsername(userDto.Username);

        //Gets correct hash for comparison
        string correctHash = loginUser.Hash;

        //Creates hash with given password
        loginUser.Hash = BuildHash(userDto.Password, loginUser.Salt);

        //Returns wether they match
        return loginUser.Hash == correctHash;
    }

    public async Task<string?> GenerateJwtIfCredentialsValid(UserDto user)
    {
        //Create the symmetric security key from configuration
        SymmetricSecurityKey securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));

        //Create signing credentials
        SigningCredentials credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        //Load the user including assigned roles
        User? dbUser = await _db.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Username == user.Username);
        if (dbUser == null)
        {
            throw new ApplicationException("User not in DB");
        }

        //Read token lifetime from appsettings
        int lifetime = int.Parse(_configuration["Jwt:Lifetime"] ?? "30");

        //Create base claims for Jwt
        List<Claim> claims = new()
        {
            new Claim(ClaimTypes.Name, dbUser.Username)
        };

        //Add role claims for authorization
        claims.AddRange(
        new Claim(ClaimTypes.Role, dbUser.Role.Name)
        );

        //Create the Jwt token
        JwtSecurityToken token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(lifetime),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
