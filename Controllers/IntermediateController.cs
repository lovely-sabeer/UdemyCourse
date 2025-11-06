using Microsoft.AspNetCore.Mvc;
using UdemyCourse.Dtos;
using UdemyCourse.Services;

namespace UdemyCourse.Controllers
{
    [ApiController]
    [Route("api/Intermediate")]
    public class IntermediateController : Controller
    {
        private readonly IntermediateService _service;
        public IntermediateController(IntermediateService intermediateService) { _service = intermediateService; }

        [HttpPost]
        public ActionResult Post([FromBody] IntermediateRm inter)
        {
            if (inter != null && inter.UserID > 0 && inter.CourseID > 0 )
            {
                try
                {
                    _service.BuyNewBook(inter);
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

        [HttpGet]
        public List<UserVm> Get()
        {
            return _service.GetData();
        }

        [HttpDelete("user_id/{UserID}/course_id/{CourseID}")]
        public ActionResult DeleteCourse([FromRoute] int UserID, int CourseID)
        {
            try
            {
                if (UserID > 0 && CourseID > 0)
                {
                    _service.DeleteEntry(UserID, CourseID);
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
