using Microsoft.AspNetCore.Mvc;
using GuestBook.Models;
using GuestBook.Repository;
using System.Security.Cryptography;
using System.Text;

namespace GuestBook.Controllers
{
    public class AccountController : Controller
    {
        IRepository repo;

        public AccountController(IRepository r)
        {
            repo = r;
        }
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await repo.GetUserByName(model.Name!);

                if (user == null)
                {
                    ModelState.AddModelError("", "Неверный логин или пароль");
                    return View(model);
                }

                string? salt = user.Salt;
                byte[] password = Encoding.Unicode.GetBytes(salt + model.Password);
                byte[] byteHash = SHA256.HashData(password);

                StringBuilder hash = new StringBuilder(byteHash.Length);
                for (int i = 0; i < byteHash.Length; i++)
                    hash.Append(string.Format("{0:X2}", byteHash[i]));

                if (user.Pwd != hash.ToString())
                {
                    ModelState.AddModelError("", "Неверный логин или пароль");
                    return View(model);
                }

                HttpContext.Session.SetString("UserName", user.Name!);
                HttpContext.Session.SetInt32("UserId", user.Id);
                HttpContext.Session.SetString("IsGuest", "false");

                return RedirectToAction("Index", "Home");
            }

            return View(model);
        }

        public IActionResult LoginAsGuest()
        {
            HttpContext.Session.SetString("IsGuest", "true");
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (await repo.UserExists(model.Name!))
                {
                    ModelState.AddModelError("Name", "Пользователь с таким логином уже существует");
                    return View(model);
                }

                byte[] saltBuf = new byte[16];
                RandomNumberGenerator randomNumberGenerator = RandomNumberGenerator.Create();
                randomNumberGenerator.GetBytes(saltBuf);

                StringBuilder sb = new StringBuilder(16);
                for (int i = 0; i < 16; i++)
                    sb.Append(string.Format("{0:X2}", saltBuf[i]));
                string salt = sb.ToString();

                byte[] password = Encoding.Unicode.GetBytes(salt + model.Password);
                byte[] byteHash = SHA256.HashData(password);

                StringBuilder hash = new StringBuilder(byteHash.Length);
                for (int i = 0; i < byteHash.Length; i++)
                    hash.Append(string.Format("{0:X2}", byteHash[i]));

                var user = new User
                {
                    Name = model.Name,
                    Pwd = hash.ToString(),
                    Salt = salt
                };

                await repo.CreateUser(user);
                await repo.Save();

                return RedirectToAction("Login");
            }

            return View(model);
        }
    }
}
