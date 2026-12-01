using Microsoft.AspNetCore.Mvc;

namespace QuanLyNhanVien.Web.Controllers;

public sealed class HomeController : Controller
{
    [HttpGet("/")]
    public IActionResult Index() => View();

    [Route("/loi/{code:int:min(400):max(599)}")]
    public IActionResult Error(int code)
    {
        Response.StatusCode = code;
        return View(code);
    }
}
