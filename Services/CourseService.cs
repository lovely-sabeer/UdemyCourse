using Microsoft.EntityFrameworkCore;
using UdemyCourse.Database;
using UdemyCourse.Dtos;
using UdemyCourse.Entities;

namespace UdemyCourse.Services
{
    public class CourseService
    {
        private readonly MyDbContext _db;
        public CourseService(MyDbContext db) { _db = db; }

        internal void AddCourse(CourseAddRm course)
        {
            _db.Courses.Add(course.ConvertToEntity());
            _db.SaveChanges();
        }

        internal List<UserVm>? GetUsers(int id)
        {
            CourseEntity? course = _db.Courses
                .Include(item => item.UserCourses)
                .ThenInclude(item => item.User)
                .FirstOrDefault(item => item.Id == id);
            if (course != null)
            {
                return course
                    .UserCourses
                    .Select(item => item.User.ConvertToUserVm())
                    .ToList();
            }
            else
            {
                return null;
            }
        }

        internal void DeleteCourse(int courseID)
        {
            CourseEntity? u = _db.Courses.FirstOrDefault(item => item.Id == courseID);
            if (u != null)
            {
                _db.Courses.Remove(u);
                //DeleteEntryByCourseId(courseID);
                _db.SaveChanges() ;
            }
        }

        public void DeleteEntryByCourseId(int courseID)
        {
            List<UserCourse>? u = _db.UserCourses.Where(item => item.CourseEntityId == courseID).ToList();
            if (u != null)
            {
                _db.UserCourses.RemoveRange(u);
                _db.SaveChanges();
            }
        }
    
    }
}