using Microsoft.AspNetCore.Mvc;
using UdemyCourse.Dtos;
using UdemyCourse.Entities;
using UdemyCourse.Services;

namespace UdemyCourse.Controllers
{
    [ApiController]
    [Route("/api/course")]
    public class CourseController : Controller
    {
        private readonly CourseService _service;
        public CourseController (CourseService service) { _service = service; }

        [HttpPost]
        public ActionResult Post([FromBody] CourseAddRm course)
        {
            if (course != null && !string.IsNullOrWhiteSpace(course.Name) && course.Duration > 0 && !string.IsNullOrWhiteSpace(course.Mentor))
            {
                try
                {
                    _service.AddCourse(course);
                    return Ok("New Course have been Enrolled");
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

        [HttpGet("{id}/users")]
        public ActionResult<List<UserVm>> Get([FromRoute] int id)
        {
            try
            {
                if (id > 0)
                {
                    List<UserVm>? u = _service.GetUsers(id);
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
                    _service.DeleteCourse(id);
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