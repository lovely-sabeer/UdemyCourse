using System.ComponentModel.DataAnnotations;
using UdemyCourse.Entities;

namespace UdemyCourse.Dtos
{
    public class IntermediateRm
    {

        [Required]
        public int UserID { get; set; }

        [Required]
        public int CourseID { get; set; }

        internal UserCourse ConvertToEntity()
        {
            return new UserCourse
            {
                UserEntityId = UserID,
                CourseEntityId = CourseID
            };
        }
    }
}
