using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using UdemyCourse.Dtos;
using UdemyCourse.Entities;
using UdemyCourse.Services;

namespace UdemyCourse.Controllers
{
    [ApiController]
    [Route("/api/user")]
    public class UserController : Controller
    {
        private readonly UserService _service;
        public UserController(UserService service) { _service = service; }

        [HttpPost("register")]
        public ActionResult Post([FromBody] UserRegisterRm user)
        {
            if(user != null && !string.IsNullOrWhiteSpace(user.Name) && !string.IsNullOrWhiteSpace(user.Email) && !string.IsNullOrWhiteSpace(user.Password))
            {
                try
                {
                    _service.RegisterNewUser(user);
                    return Ok("User Created Successfully");
                }
                catch(Exception ex)
                {
                    Console.WriteLine(ex);
                    return StatusCode(500, "Internal Server Error");
                }
            }
            else
            {
                return BadRequest();
            }
        }

        [HttpPost("login")]
        public ActionResult<UserVm> Post([FromBody] UserLoginRm user)
        {
            if (user != null && !string.IsNullOrWhiteSpace(user.Email) && !string.IsNullOrWhiteSpace(user.Password))
            {
                try
                {
                    UserEntity? u =  _service.LoginUser(user);
                    if (u != null)
                    {
                        return Ok(u.ConvertToUserVm());
                    }
                    return Unauthorized("Incorrect Username or Password");
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex);
                    return StatusCode(500, "Internal Server Error");
                }
            }
            else
            {
                return BadRequest();
            }
        }

        [HttpGet("{Id}/courses")]
        public ActionResult<List<CourseVm>> Get([FromRoute] int Id)
        {
            try
            {
                if (Id > 0)
                {
                    List<CourseVm>? u = _service.GetCourses(Id);
                    if (u != null && u.Count > 0)
                    {
                        return Ok(u);
                    }
                    return NoContent();
                }
                else
                {
                    return BadRequest("Incorrect UserID");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return StatusCode(500, "Internal Server Error");
            }
        }

        [HttpDelete("{id}")]
        public ActionResult DeleteCourse(int id)
        {
            try
            {
                if (id > 0)
                {
                    _service.DeleteUser(id);
                    return Ok();
                }
                else
                {
                    return BadRequest();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return StatusCode(500, "Internal Server Error");
            }
        }
 
    }
}