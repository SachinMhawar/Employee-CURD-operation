using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PeopleHub.Data;
using PeopleHub.Models.Entities;

namespace PeopleHub.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeDbController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public EmployeDbController(ApplicationDbContext  dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpGet]
        public IActionResult GetAllEmployees()
        {
           var AllEmployee =  dbContext.Employees.ToList();

            return Ok(AllEmployee);
        }

        [HttpPost]
        public IActionResult AddAllEmployees(AddEmployeeDto addEmployeeDto)
        {
            var AddEmployee = new EmployeeStructure()
            {
                Name = addEmployeeDto.Name,
                Age = addEmployeeDto.Age,
                City = addEmployeeDto.City,
                Salary = addEmployeeDto.Salary
            };

            dbContext.Employees.Add(AddEmployee);
            dbContext.SaveChanges();
            return Ok(AddEmployee);
        }

        [HttpGet]
        [Route ("{id:guid}")]
        public IActionResult GetEmployeeById(Guid id)
        {
           var SingleEmployee  = dbContext.Employees.Find(id);

            if(SingleEmployee is null)
            {
                return NotFound();
            }

            dbContext.SaveChanges();
            return Ok(SingleEmployee);
        }

        [HttpPut]
        [Route("{id:guid}")]
        public IActionResult UpdateAllEmployee(Guid id, UpdateEmployeeDto updateEmployeeDto)
        {
            var UpdateEmployee = dbContext.Employees.Find(id);

            if (UpdateEmployee is null)
            {
                return NotFound();
            }

            UpdateEmployee.Name = updateEmployeeDto.Name;
            UpdateEmployee.Age = updateEmployeeDto.Age;
            UpdateEmployee.City = updateEmployeeDto.City;
            UpdateEmployee.Salary = updateEmployeeDto.Salary;

            dbContext.SaveChanges();
            return Ok(UpdateEmployee);
        }

        [HttpDelete]
        [Route("{id:guid}")]
        public IActionResult DeleteAllEmployee(Guid id)
        {

            var DeleteEmployee  = dbContext.Employees.Find(id);

            if(DeleteEmployee is null)
            {
                NotFound();
            }
            dbContext.Employees.Remove(DeleteEmployee);
            dbContext.SaveChanges();
            return Ok();


        }




    }
}
