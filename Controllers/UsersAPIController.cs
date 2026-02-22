using CoreWeb.Data;
using CoreWeb.Models;
using CoreWeb.Models.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CoreWeb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersAPIController : ControllerBase
    {
        private readonly ApplicationDBContext dBContext;

        public UsersAPIController(ApplicationDBContext dBContext)
        {
            this.dBContext = dBContext;
        }
    
        [HttpPost("UserSave")]
        public IActionResult UserSave(AddUserDTO addUser)
        {
           

            try
            {
                int userId=dBContext.Users.Max(e=>(int?)e.User_Id??0) +1;

                var userEntity = new User()
                {
                    User_Id=userId,         
                    User_Name = addUser.User_Name,
                    User_Email = addUser.User_Email,
                    User_Password = addUser.User_Password,
                    User_Username = addUser.User_Username,
                    User_Phone = addUser.User_Phone
                };

                dBContext.Users.Add(userEntity);
                dBContext.SaveChanges();

               return Ok(new { status = true, message = "User saved successfully." });


              
            }
            catch (Exception ex) {

                // Return a meaningful error message
                return BadRequest(new { status = false, message = ex.Message });
            }

           
        }

        [HttpGet("UsersGet")]
        public IActionResult UsersGet()
        {
           var result= dBContext.Users.ToList();

            return Ok(result);
        }


        [HttpGet("LoginUser")]
        public IActionResult LoginUser(string username, string password)
        {
            

            var user = dBContext.Users.FirstOrDefault(e => e.User_Username == username && e.User_Password == password);

            if(user!= null)
            {
                var userDet = new
                {
                    Name = user.User_Name,
                    Email = user.User_Email,
                    Phone = user.User_Phone

                };



                return Ok(new { Details = userDet,status=true,message="Success" });


               
            }
            else
            {
                return Unauthorized(new { status = false, message = "Invalid username or password." });
            }
        }

    }
}
