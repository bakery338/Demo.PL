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

namespace Demo.BL.Services
{
    public class AuthServices : IAuthServices
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> signInManager;
        private readonly IOptions<JwtHelper> jwt;

        public AuthServices(
          UserManager<ApplicationUser> _userManager,
          SignInManager<ApplicationUser> _signInManager,IOptions<JwtHelper> jwt)
        {
            userManager = _userManager;
            signInManager = _signInManager;
            this.jwt = jwt;
        }
        //================


        public string GenerateJwtToken()
        {
            throw new NotImplementedException();
        }

        public Task<AuthDTO> LoginAsync(LoginDTO model)
        {
            throw new NotImplementedException();
        }

        public Task RegistrationAsync()
        {
            throw new NotImplementedException();
        }
    }

    public interface IAuthServices
    {
        Task<AuthDTO> LoginAsync(LoginDTO model);
        Task RegistrationAsync();
        string GenerateJwtToken();

    }
}
