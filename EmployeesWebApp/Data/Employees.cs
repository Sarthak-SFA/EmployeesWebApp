using System.ComponentModel.DataAnnotations;

namespace EmployeesWebApp.Web.Data;

public sealed class Employees
{
    [Key] public int IdentityID { get; set; }
    [StringLength(100)] public required string Name { get; set; }
    [StringLength(100)] public required string MotherName { get; set; }
}