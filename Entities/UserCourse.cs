using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UdemyCourse.Entities
{
    public class UserCourse
    {
        [Key]
        public int Id { get; set; }


        public int UserEntityId { get; set; }

        [ForeignKey(nameof(UserEntityId))]
        public UserEntity? User { get; set; }


        public int CourseEntityId { get; set; }

        [ForeignKey(nameof(CourseEntityId))]
        public CourseEntity? Course { get; set; }
    }
}
