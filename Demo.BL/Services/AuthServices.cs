using Demo.BL.Helper;
using Demo.BL.Mapper;
using Demo.BL.Model;
using Demo.DAL.Extend;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;

namespace Demo.BL.Services
{
    public class AuthServices : IAuthServices
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> signInManager;
        private readonly JwtHelper jwt;

        public AuthServices(
          UserManager<ApplicationUser> _userManager,
          SignInManager<ApplicationUser> _signInManager,IOptions<JwtHelper> jwt)
        {
            userManager = _userManager;
            signInManager = _signInManager;
            this.jwt = jwt.Value;
        }
        //================


        public string GenerateJwtToken()
        {
            var TokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(jwt.Key);

            var TokenDescriptor = new Microsoft.IdentityModel.Tokens.SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(ClaimTypes.NameIdentifier,Guid.NewGuid().ToString()),
                }),
                Expires = DateTime.UtcNow.AddMinutes(6),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key),SecurityAlgorithms.HmacSha256Signature),
                Issuer = jwt.Issuer,

            };
            var token = TokenHandler.CreateToken(TokenDescriptor);
            return TokenHandler.WriteToken(token);
        }
        //====
        public async Task<AuthDTO> LoginAsync(LoginDTO model)
        {
            var user = await userManager.FindByNameAsync(model.UserName);
            if(user == null)
            {
                return new AuthDTO { Message = "Invalid UserName", IsAuthenticated = false };
            }
            var result = await signInManager.PasswordSignInAsync(user, model.Password,false,false);
            if(result.Succeeded)
            {
                var jwtSecuerityToken = GenerateJwtToken();
                return new AuthDTO { Message = "Login Success", IsAuthenticated = true,Token= jwtSecuerityToken };
            }
            else
            {
                return new AuthDTO { Message = "Invalid Password", IsAuthenticated = false };
            }
        }

    //===============
        public async Task RegistrationAsync()
        {
            var user = await userManager.FindByEmailAsync("testuser@gmail.com");

            if (user == null)
            {
                ApplicationUser defaultUser = new ApplicationUser()
                {
                    UserName = "testuser",
                    Email = "testuser@gmail.com"
                    
                };
                var result = await userManager.CreateAsync(defaultUser, "Aa@123456");
            }
        }
    }

    public interface IAuthServices
    {
        Task<AuthDTO> LoginAsync(LoginDTO model);
        Task RegistrationAsync();
        string GenerateJwtToken();

    }
}
