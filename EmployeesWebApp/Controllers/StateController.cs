
using EmployeesWebApp.Web.Data;
using Microsoft.AspNetCore.Mvc;

namespace EmployeesWebApp.Web.Controllers;

public sealed class StateController : Controller
{
    public IActionResult Index()
    {
        AppDbContext dbContext = new();
        IReadOnlyList<string> names = dbContext.EmployeeDetails.Select(Employees => Employees.Name).ToArray();
        return View(names);
    }
}
