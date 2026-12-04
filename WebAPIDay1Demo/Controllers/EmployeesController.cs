using Microsoft.AspNetCore.Mvc;
using WebAPIDay1Demo.Models;

namespace WebAPIDay1Demo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {

        public List<Employee> GetEmployees()
        {
            return Employee.employees;
        }
    }
}
