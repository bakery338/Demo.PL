

using Demo.BL.Model;
using Demo.DAL.Extend;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Threading.Tasks;

namespace Demo.PL.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> usermanger;
        private readonly SignInManager<ApplicationUser> signInManager;

        public AccountController(UserManager<ApplicationUser> _usermanger,SignInManager<ApplicationUser> _signInManager)
        {
            usermanger = _usermanger;
            signInManager = _signInManager;
        }

        #region login
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginDTO model)
        {
            var user= await usermanger.FindByEmailAsync(model.Email);

            if (user != null)
            {
                    var result = await signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, false);
                    if (result.Succeeded)
                    {
                        return RedirectToAction("Index", "Home");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Invalid  Password");
                    }
            }
            else 
            {
              
                ModelState.AddModelError("", "Invalid Email Addres  not found");

            }


            return View();
        }

        #endregion


        #region Registeration
        public IActionResult Registration()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Registration(RegistrationDTO model)
        {
            var user = new ApplicationUser
            {
                UserName = model.UserName,
                Email = model.Email,
                Isagree = model.IsAgree
            };

            if(ModelState.IsValid)
            {
                var result = await usermanger.CreateAsync(user, model.Password);
                if (result.Succeeded)
                {
                    return RedirectToAction("Login");
                }
                else
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                }
            }
            
            return View(model);
        }

        #endregion


        #region Singout
        [HttpPost]
        public async Task<IActionResult> Logoff()
        {
            await signInManager.SignOutAsync();
           
            return RedirectToAction("Login");
        }
        #endregion

        #region Forgot Password
        public IActionResult ForgotPassword()
        {
            return View();
        }
        public IActionResult ConfirmForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordDTO model)
        {
            var user = await usermanger.FindByEmailAsync(model.Email);
            if (user != null)
            {
                // Generate password reset token
                var token = await usermanger.GeneratePasswordResetTokenAsync(user);
                // Here, you would typically send the token to the user's email address.
                // For demonstration purposes, we'll just redirect to a confirmation view.

                // Create reset link
                var resetLink = Url.Action("ResetPassword", "Account",
                    new { email = model.Email, Token = token }, Request.Scheme);

                //MailSender.MailSend("Reset Password", resetLink, model.Email);

                EventLog log= new EventLog();
                log.Source = "DemoApp";
                log.WriteEntry(resetLink, EventLogEntryType.Information);

                return RedirectToAction("ConfirmForgotPassword");
                
            }

            return RedirectToAction("ConfirmForgotPassword");

        }

        #endregion

        #region Reset Password
        public IActionResult ResetPassword(string email,string token)
        {
            if (email == null || token == null)
            {
                ModelState.AddModelError("", "Invalid password reset token.");
            }
            return View();
        }
        public IActionResult ConfirmResetPassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordDTO model)
        {
            var user = await usermanger.FindByEmailAsync(model.Email);
            if (user != null)
            {
                var result = await usermanger.ResetPasswordAsync(user, model.Token, model.Password);
                if (result.Succeeded)
                {
                    return RedirectToAction("ConfirmResetPassword");
                }
                else
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                }
                return View(model);
            }
           
            return View(model);
        }

        #endregion


        #region Access Denied
        public async Task<IActionResult> AccessDenied()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }
        #endregion


    }
}
