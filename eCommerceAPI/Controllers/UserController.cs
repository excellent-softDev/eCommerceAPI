using eCommerceAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Models;
using System.ComponentModel.DataAnnotations;
using System.Net.Mail;

namespace eCommerceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : Controller
    {
        private static List<UserDTO> userList = new List<UserDTO>()
        {
            new UserDTO
    {
        FirstName = "Thabo",
        LastName = "Mokoena",
        PhoneNumber = "0824567890",
        EmailAddress = "thabo.mokoena@example.co.za",
        Address = "1237 Motswedi Street, Soweto, Johannesburg"
    },

    new UserDTO
    {
        FirstName = "Anele",
        LastName = "Dlamini",
        PhoneNumber = "0731125566",
        EmailAddress = "anele.dlamini@example.com",
        Address = "45 Sunrise Park, Bluff, Durban"
    },

    new UserDTO
    {
        FirstName = "Karabo",
        LastName = "Modise",
        PhoneNumber = "0617782345",
        EmailAddress = "karabo.modise@example.co.za",
        Address = "18 Phomolong Section, Tembisa, Gauteng"
    },

    new UserDTO
    {
        FirstName = "Naledi",
        LastName = "Radebe",
        PhoneNumber = "0723349876",
       EmailAddress = "naledi.radebe@example.com",
        Address = "7 Rondebosch Lane, Rondebosch, Cape Town"
    }
        };



        //constraint routes - if we have the same routes {name:string}

        [HttpGet("{name}")]
        public IActionResult GetUser(string name)
        {
            //get user by name

            var userObject = userList.FirstOrDefault(u => u.FirstName == name || u.LastName == name);

            if(userObject is null)
            {
                return NoContent();
            }

            return Ok(userObject);
        }

        //optional parameters 

        [HttpGet("info")]
        public IActionResult GetInfo(int? id, string? name, int? page)
        {

            if(id != null || name != null || page != null)
            {
                // create anonymous object
                var anonymousObj = new
                {
                    Id = id, Name = name,Page = page,
                    ErrorMessage = "The search functionality is not supported yet"
                };
                return Ok(anonymousObj);
            }

            List<string> listInfo = new List<string>() { "Info 1", "Info 2", "Info 3", "Info 4" };
            return Ok(listInfo);
        }


        [HttpGet]
        public IActionResult GetUsers()
        {
            if(userList is not null)
            {
                return Ok(userList);
            }
            return NoContent();

        }

        [HttpGet("{id:int}")]
        public IActionResult GetUser(int id)
        {
            if(id >= 0 && id < userList.Count)
            {
                return Ok(userList[id]);
            }
            return NotFound();
        }

        [HttpPost]
        public IActionResult CreateUser(UserDTO user)
        {
            // user.eMAIL.Equals("user@xample.com")
            if(user.EmailAddress.ToString() == "example@gmail.com")
            {
                ModelState.AddModelError("EmailAddress", "This email is not authorized");
                return BadRequest(ModelState);
            }
                    
            if (user.FirstName != null)
            {
                userList.Add(user);               
            }
            return Ok();

        }

        [HttpPut]
        public IActionResult UpdateUser(int id, UserDTO user)
        {
            if (user.EmailAddress.Equals("example@gmail.com"));
            {
                ModelState.AddModelError("EmailAddress", "This Email Address is not authorized");
                return BadRequest(ModelState);
            }

            if (id >=0 && id < userList.Count )
            {
                userList[id] = user;
            }

            return Ok();
            
        }

        [HttpDelete]
        public IActionResult DeleteUser(int id)
        {
            if (id >= 0 && id < userList.Count)
            {
                userList.RemoveAt(id);
            }

            return NoContent();
        }

    }
}
