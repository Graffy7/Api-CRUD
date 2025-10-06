using Api_2.Dbset.Adddb;
using Api_2.model.Employee;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata.Ecma335;

namespace Api_2.Controllers
{
    //localhost:xxxx/api/Employee
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
        
    {
        private readonly AppDBcontext dbcontext;
        public EmployeeController(AppDBcontext dbcontext)
        {
            this.dbcontext = dbcontext;
            
        }
        [HttpGet]
        public IActionResult GetAllEmployee() 
        {
           var allemployee= dbcontext.Employees.ToList();


            return Ok(allemployee);
        
        }
        [HttpGet]

        [Route("{id:guid}")]
        public IActionResult Getemployebyid(Guid id) 
        {

            var Employeeid=dbcontext.Employees.Find(id);

            if(Employeeid is null) 
            {

                return NotFound();
            
            }
            return Ok (Employeeid);
        
        
        }

        [HttpPost]

        public IActionResult AddEmployee(EmployeeDbo employedbo) 
        {
            var addemployee = new Employee()
            {
                Name = employedbo.Name,
                Email = employedbo.Email,
                Phone = employedbo.Phone,
                Salary = employedbo.Salary


            };
            dbcontext.Employees.Add(addemployee);
            dbcontext.SaveChanges();

            return Ok (addemployee);
        
        
        }


        [HttpPut]
        [Route("{id:guid}")]

        public IActionResult UpdateEmployee(Guid id,UpdateEmployee updateemployee) 
        {
            var employeeid=dbcontext.Employees.Find(id);

            if (employeeid is null) 
            {
                return NotFound();
            
            }
            employeeid.Name = updateemployee.Name;
            employeeid.Phone = updateemployee.Phone;
            employeeid.Email = updateemployee.Email;
            employeeid.Salary = updateemployee.Salary;
            dbcontext.SaveChanges ();
            
            return Ok (employeeid);



        }

        [HttpDelete]
        [Route("{id:guid}")]
        public IActionResult RemoveEmployee(Guid id) 
        {
            var employeeid = dbcontext.Employees.Find(id);
            
            if(employeeid is null) 
            {

                return NotFound();
            
            }
            dbcontext.Employees.Remove(employeeid);
            dbcontext.SaveChanges();
            return Ok();
        
        }
    }
}
