using Hidden.Data;
using Microsoft.AspNetCore.Mvc;

namespace Hidden.Controllers;

public class UsersController : Controller
{
    private readonly MysqlDbContext _context;

    public UsersController(MysqlDbContext context)
    {
        _context = context;
    }
    public IActionResult Index()
    {
        var users = _context.users.ToList();
        return View(users);
    }
}