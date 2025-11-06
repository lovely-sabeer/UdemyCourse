using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using UdemyCourse.Dtos;

namespace UdemyCourse.Entities
{
    [Table("Courses")]
    public class CourseEntity
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public int Duration { get; set; }
        public string Mentor { get; set; }

        public ICollection<UserCourse> UserCourses { get; set; } = [];

        public CourseVm ConvertToVm()
        {
            return new CourseVm
            {
                Id = Id,
                Name = Name,
                Duration = Duration,
                Mentor = Mentor,
            };
        }
    }
}
