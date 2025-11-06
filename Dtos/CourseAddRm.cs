using UdemyCourse.Entities;

namespace UdemyCourse.Dtos
{
    public class CourseAddRm
    {
        public string Name { get; set; }
        public int Duration { get; set; }
        public string Mentor { get; set; }

        public CourseEntity ConvertToEntity()
        {
            return new CourseEntity
            {
                Name = Name,
                Duration = Duration,
                Mentor = Mentor,
            };
        }
    }
}