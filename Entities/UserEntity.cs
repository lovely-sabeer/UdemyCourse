using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using UdemyCourse.Dtos;

namespace UdemyCourse.Entities
{
    [Table("Users")]
    public class UserEntity
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }

        public ICollection<UserCourse> UserCourses { get; set; } = [];

        public UserVm ConvertToUserVm()
        {
            return new UserVm
            {
                Id = Id,
                Name = Name,
                Email = Email
            };
        }

    }
}
