using Microsoft.EntityFrameworkCore;
using UdemyCourse.Entities;

namespace UdemyCourse.Database
{
    public class MyDbContext : DbContext
    {
        public DbSet<UserEntity> Users { get; set; }
        public DbSet<CourseEntity> Courses { get; set; }
        public DbSet<UserCourse> UserCourses { get; set; }

        public MyDbContext(DbContextOptions<MyDbContext> options) : base(options) { }

    }
}
