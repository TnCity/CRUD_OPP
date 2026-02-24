using System.Net;
using System.Net.Mail;
using CRUD_OPP.Data;
using CRUD_OPP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CRUD_OPP.Controllers
{
    public class UserController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        public UserController(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        //------------------------------------ User Registration ---------------------------

        public IActionResult Registration()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registration(UserReg user)
        {
            if (ModelState.IsValid)
            {
                _context.UserReg.Add(user);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index", "Home");
            }
            return View(user);
        }

        //------------------------------------ Login ---------------------------

        public IActionResult Login()
        {
            GenerateCaptcha();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(UserLogin model, string CaptchaInput)
        {
            var storedCaptcha = HttpContext.Session.GetString("Captcha");

            if (storedCaptcha == null || storedCaptcha != CaptchaInput)
            {
                ViewBag.CaptchaError = "Invalid Captcha";
                GenerateCaptcha();
                return View(model);
            }

            if (ModelState.IsValid)
            {
                var user = await _context.UserReg
                    .FirstOrDefaultAsync(x =>
                        x.MailId == model.MailId &&
                        x.Password == model.Password);

                if (user != null)
                {
                    HttpContext.Session.SetString("UserEmail", user.MailId);
                    HttpContext.Session.SetString("UserName", user.FullName);

                    return RedirectToAction("Index", "Products");
                }

                ModelState.AddModelError("", "Invalid Email or Password");
            }

            GenerateCaptcha();
            return View(model);
        }

        //------------------------------------ Captcha ---------------------------

        [HttpGet]
        public IActionResult RefreshCaptcha()
        {
            var captcha = GenerateCaptcha();
            return Json(captcha);
        }

        private string GenerateCaptcha()
        {
            var random = new Random();
            var captcha = random.Next(1000, 9999).ToString();

            HttpContext.Session.SetString("Captcha", captcha);
            ViewBag.Captcha = captcha;

            return captcha;
        }

        //------------------------------------ Forgot Password ---------------------------

        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                ViewBag.Message = "Email is required";
                return View();
            }

            var user = await _context.UserReg
                .FirstOrDefaultAsync(u => u.MailId == email);

            if (user == null)
            {
                ViewBag.Message = "Email not found";
                return View();
            }

            string token = Guid.NewGuid().ToString();

            user.ResetToken = token;
            user.TokenExpiry = DateTime.Now.AddMinutes(30);

            await _context.SaveChangesAsync();

            var resetLink = Url.Action(
                "ResetPassword",
                "User",
                new { token = token },
                Request.Scheme);

            await SendEmail(user.MailId, resetLink);

            ViewBag.Message = "Reset link sent to your email.";
            return View();
        }

        //------------------------------------ Reset Password ---------------------------

        public async Task<IActionResult> ResetPassword(string token)
        {
            if (token == null)
                return BadRequest();

            var user = await _context.UserReg
                .FirstOrDefaultAsync(u =>
                    u.ResetToken == token &&
                    u.TokenExpiry > DateTime.Now);

            if (user == null)
                return BadRequest("Invalid or expired token");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(string token, string newPassword)
        {
            var user = await _context.UserReg
                .FirstOrDefaultAsync(u =>
                    u.ResetToken == token &&
                    u.TokenExpiry > DateTime.Now);

            if (user == null)
                return BadRequest("Invalid or expired token");

            user.Password = newPassword; // ⚠ Hash in production
            user.ResetToken = null;
            user.TokenExpiry = null;

            await _context.SaveChangesAsync();

            return RedirectToAction("Login");
        }

        //------------------------------------ Send Email ---------------------------

        private async Task SendEmail(string toEmail, string resetLink)
        {
            var email = _configuration["EmailSettings:Email"];
            var password = _configuration["EmailSettings:Password"];

            var smtpClient = new SmtpClient("smtp.gmail.com")
            {
                Port = 587,
                EnableSsl = true,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(email, password)
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(email),
                Subject = "Password Reset",
                Body = $"Click here to reset your password: <a href='{resetLink}'>Click Here</a>",
                IsBodyHtml = true
            };

            mailMessage.To.Add(toEmail);

            await smtpClient.SendMailAsync(mailMessage);
        }

        //------------------------------------ Logout ---------------------------

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}