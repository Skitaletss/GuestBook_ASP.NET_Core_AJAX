using Microsoft.AspNetCore.Mvc;
using GuestBook.Models;
using GuestBook.Repository;

namespace GuestBook.Controllers
{
    public class HomeController : Controller
    {
        IRepository repo;

        public HomeController(IRepository r)
        {
            repo = r;
        }

        public IActionResult Index()
        {
            string? userName = HttpContext.Session.GetString("UserName");
            int? userId = HttpContext.Session.GetInt32("UserId");

            ViewBag.UserName = userName;
            ViewBag.UserId = userId;
            ViewBag.IsGuest = HttpContext.Session.GetString("IsGuest") == "true";

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetMessages()
        {
            var messages = await repo.GetAllMessages();
            return Json(messages);
        }

        [HttpGet]
        public IActionResult GetUserInfo()
        {
            string? userName = HttpContext.Session.GetString("UserName");
            int? userId = HttpContext.Session.GetInt32("UserId");
            bool isGuest = HttpContext.Session.GetString("IsGuest") == "true";

            return Json(new
            {
                userName = userName,
                userId = userId,
                isGuest = isGuest,
                isAuthenticated = userId != null && !isGuest
            });
        }

        [HttpPost]
        public async Task<IActionResult> AddMessage([FromBody] AddMessageViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return Json(new { success = false, message = "Введите текст сообщения" });
            }

            int? userId = HttpContext.Session.GetInt32("UserId");
            
            if (userId == null)
            {
                return Json(new { success = false, message = "Необходимо авторизоваться" });
            }

            var message = new Message
            {
                IdUser = userId.Value,
                MessageText = model.MessageText,
                MessageDate = DateTime.Now
            };

            await repo.CreateMessage(message);
            await repo.Save();

            return Json(new { success = true });
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }
    }
}
