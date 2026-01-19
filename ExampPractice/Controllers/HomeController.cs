using System.Diagnostics;
using System.Threading.Tasks;
using ExampPractice.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ExampPractice.Controllers;

public class HomeController : Controller
{
    private readonly IMemberService _memberService;

    public HomeController(IMemberService memberService)
    {
        _memberService = memberService;
    }

    public async Task<IActionResult> Index()
    {
        var members = await _memberService.GetAllAsync();
        return View(members);
    }

    
}
