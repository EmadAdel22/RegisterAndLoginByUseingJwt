using loginRegisterJWT.helpers;
using loginRegisterJWT.models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using loginRegisterJWT.helpers;

namespace loginRegisterJWT.Services
{
    public class AuthService : IAuthServic
    {
        public readonly UserManager<AplicationUser> _userManager;
        private readonly jwt _jwt;
        public AuthService(UserManager<AplicationUser> userManager , IOptions<jwt> Jwt) {

            _userManager = userManager;
            _jwt = Jwt.Value;


        }

      

        public async Task<AuthMOdel> RegisterAsync(registerModel model)
        {
            if (await _userManager.FindByEmailAsync(model.Email) is not null)
                return new AuthMOdel { message = "email is already exist" };

            if (await _userManager.FindByNameAsync(model.UserName) is not null)
                return new AuthMOdel { message = "UserName is already exist" };

            var user = new AplicationUser
            {
                UserName = model.UserName,
                Email = model.Email,
                FirstName = model.FirstName,
                lastName = model.LastName,

            };

            var result = await _userManager.CreateAsync(user);

            await _userManager.AddToRoleAsync(user, "User");

            var securitytoken = await CreateJwtToken(user);
            return new AuthMOdel
            {
                email = user.Email,
                expiration = securitytoken.ValidTo,
                isAuth = true,
                roles = new List<string> { "User" },
                token = new JwtSecurityTokenHandler().WriteToken(securitytoken),
                username = user.UserName,

            };
        }

        public async Task<AuthMOdel> GetTokenAsync(tokenREquestModel model)
        {
            var authModel = new AuthMOdel();

            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user is null || !await _userManager.CheckPasswordAsync(user, model.Password))
            {
                authModel.message = "Email or Password is incorrect!";
                return authModel;
            }

            var jwtSecurityToken = await CreateJwtToken(user);
            var rolesList = await _userManager.GetRolesAsync(user);

            authModel.isAuth = true;
            authModel.token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);
            authModel.email = user.Email;
            authModel.username = user.UserName;
            authModel.expiration = jwtSecurityToken.ValidTo;
            authModel.roles = rolesList.ToList();

            return authModel;
        }
        private async Task<JwtSecurityToken> CreateJwtToken(AplicationUser user)
        {
            var userClaims = await _userManager.GetClaimsAsync(user);
            var roles = await _userManager.GetRolesAsync(user);
            var roleClaims = new List<Claim>();

            foreach (var role in roles)
                roleClaims.Add(new Claim("roles", role));

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.UserName),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim("uid", user.Id)
            }
            .Union(userClaims)
            .Union(roleClaims);

            var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.key));
            var signingCredentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);

            var jwtSecurityToken = new JwtSecurityToken(
                issuer: _jwt.issuer,
                audience: _jwt.Audinces,
                claims: claims,
                expires: DateTime.Now.AddDays(_jwt.duration),
                signingCredentials: signingCredentials);

            return jwtSecurityToken;
        }
    }

}
    

