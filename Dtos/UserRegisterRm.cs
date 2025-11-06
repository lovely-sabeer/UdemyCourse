using UdemyCourse.Entities;

namespace UdemyCourse.Dtos
{
    public class UserRegisterRm
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }

        public UserEntity ConvertToEntity()
        {
            return new UserEntity
            {
                Name = Name,
                Email = Email,
                Password = Password
            };
        }
    }
}
